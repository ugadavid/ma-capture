using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace MaCapture;

// La sélection et BitBlt utilisent les pixels physiques de l'écran principal.
// Seul le dessin du cadre WPF est en unités indépendantes de la résolution.
static class ScreenCapture
{
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct Pixel(int X, int Y);
    [StructLayout(LayoutKind.Sequential)]
    readonly record struct Bounds(int Left, int Top, int Right, int Bottom);

    [DllImport("user32")] static extern int GetSystemMetrics(int index);
    [DllImport("user32")] static extern bool GetCursorPos(out Pixel point);
    [DllImport("user32")] static extern nint WindowFromPoint(Pixel point);
    [DllImport("user32")] static extern nint GetAncestor(nint window, int flags);
    [DllImport("user32", EntryPoint = "GetWindowLongW")] static extern int GetStyle(nint window, int index);
    [DllImport("user32", EntryPoint = "SetWindowLongW")] static extern int SetStyle(nint window, int index, int style);
    [DllImport("user32")] static extern bool IsWindowVisible(nint window);
    [DllImport("user32")] internal static extern bool IsIconic(nint window);
    [DllImport("user32")] static extern bool SetForegroundWindow(nint window);
    [DllImport("dwmapi")] static extern int DwmGetWindowAttribute(nint window, int attribute, out Bounds bounds, int size);
    [DllImport("dwmapi")] static extern int DwmFlush();
    [DllImport("user32")] static extern nint GetDC(nint window);
    [DllImport("user32")] static extern int ReleaseDC(nint window, nint dc);
    [DllImport("gdi32")] static extern nint CreateCompatibleDC(nint dc);
    [DllImport("gdi32")] static extern nint CreateCompatibleBitmap(nint dc, int width, int height);
    [DllImport("gdi32")] static extern nint SelectObject(nint dc, nint bitmap);
    [DllImport("gdi32")] static extern bool DeleteObject(nint bitmap);
    [DllImport("gdi32")] static extern bool DeleteDC(nint dc);
    [DllImport("gdi32", SetLastError = true)]
    static extern bool BitBlt(nint dest, int x, int y, int width, int height, nint src, int left, int top, uint operation);

    internal static Int32Rect Region(Pixel a, Pixel b, int width, int height)
    {
        int left = Math.Clamp(Math.Min(a.X, b.X), 0, width);
        int top = Math.Clamp(Math.Min(a.Y, b.Y), 0, height);
        int right = Math.Clamp(Math.Max(a.X, b.X), 0, width);
        int bottom = Math.Clamp(Math.Max(a.Y, b.Y), 0, height);
        if (right <= left || bottom <= top) return Int32Rect.Empty;
        // Le pointeur s'arrête sur le dernier pixel, pas au-delà.
        if (right == width - 1) right++;
        if (bottom == height - 1) bottom++;
        return new(left, top, right - left, bottom - top);
    }

    internal static Rect Frame(Int32Rect r, double scale) =>
        new(r.X / scale, r.Y / scale, r.Width / scale, r.Height / scale);

    static Int32Rect WindowBounds(nint target, int width, int height)
    {
        // DWMWA_EXTENDED_FRAME_BOUNDS exclut la marge invisible de redimensionnement.
        if (target == 0 || !IsWindowVisible(target) || IsIconic(target) ||
            DwmGetWindowAttribute(target, 9, out var r, Marshal.SizeOf<Bounds>()) != 0) return Int32Rect.Empty;
        int x = Math.Max(0, r.Left), y = Math.Max(0, r.Top);
        int w = Math.Min(width, r.Right) - x, h = Math.Min(height, r.Bottom) - y;
        return w > 0 && h > 0 ? new(x, y, w, h) : Int32Rect.Empty;
    }

    static nint TargetAt(Pixel p) => GetAncestor(WindowFromPoint(p), 2); // GA_ROOT

    internal readonly record struct Selection(Int32Rect Area, nint Window, Pixel Point);

    internal static Selection? Select(int mode)
    {
        int width = GetSystemMetrics(0), height = GetSystemMetrics(1);
        if (mode == 0) return new Selection(new(0, 0, width, height), 0, default);
        bool window = mode == 2;
        var canvas = new Canvas { Background = BrushOf("#28142342") };
        var border = Box(null, "#1579baff", 0, "#56b1ff");
        border.BorderThickness = new(2);
        canvas.Children.Add(border);
        var hint = Box(Label(window ? "Clique sur une fenêtre   ·   Échap pour annuler" :
            "Trace un rectangle   ·   Échap pour annuler", 13, White, Semi), "#ed263a5b", 10, padding: 11);
        hint.VerticalAlignment = Top;
        hint.HorizontalAlignment = HorizontalAlignment.Center;
        var overlay = new Window
        {
            Title = "Ma Capture · Sélection", Topmost = true, WindowStyle = WindowStyle.None,
            AllowsTransparency = true, Background = Brushes.Transparent, ShowInTaskbar = false,
            ResizeMode = ResizeMode.NoResize, Cursor = Cursors.Cross, Left = 0, Top = 0,
            Width = SystemParameters.PrimaryScreenWidth, Height = SystemParameters.PrimaryScreenHeight,
            Content = new Grid { Children = { canvas, hint.Pad(0, 18) } }
        };
        var handle = new WindowInteropHelper(overlay).EnsureHandle();
        var scale = VisualTreeHelper.GetDpi(overlay).DpiScaleX;
        Pixel? anchor = null;
        nint target = 0;
        Int32Rect rect = Int32Rect.Empty;
        bool cancelled = false, finished = false;
        nint Underneath(Pixel p)
        {
            // Rendre le calque traversable juste le temps du test de point.
            const int extended = -20, transparent = 0x20;
            int style = GetStyle(handle, extended);
            SetStyle(handle, extended, style | transparent);
            try { return TargetAt(p); }
            finally { SetStyle(handle, extended, style); }
        }
        void Finish(bool cancel)
        {
            if (finished) return;
            finished = true;
            cancelled = cancel;
            overlay.Close();
        }
        overlay.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) Finish(true); };
        overlay.MouseRightButtonDown += (_, _) => Finish(true);
        overlay.Deactivated += (_, _) => { if (overlay.IsVisible) Finish(false); };
        overlay.MouseLeftButtonDown += (_, _) =>
        {
            if (!GetCursorPos(out var p) || !overlay.CaptureMouse()) { Finish(false); return; }
            anchor = p;
            if (window) target = Underneath(p);
        };
        overlay.MouseMove += (_, _) =>
        {
            if (!GetCursorPos(out var p)) return;
            var region = window ? WindowBounds(anchor.HasValue ? target : Underneath(p), width, height)
                : anchor is Pixel a ? Region(a, p, width, height) : Int32Rect.Empty;
            var box = Frame(region, scale);
            Canvas.SetLeft(border, box.X);
            Canvas.SetTop(border, box.Y);
            border.Width = box.Width;
            border.Height = box.Height;
        };
        bool confirmed = false;
        overlay.MouseLeftButtonUp += (_, _) =>
        {
            if (anchor is not Pixel a || !GetCursorPos(out var p)) { Finish(false); return; }
            rect = window ? WindowBounds(target, width, height) : Region(a, p, width, height);
            confirmed = !rect.IsEmpty;
            Finish(false);
        };
        overlay.Closing += (_, _) => { if (!finished) cancelled = true; finished = true; };
        overlay.ShowDialog();
        if (cancelled) return null;
        if (!confirmed) throw new InvalidOperationException();
        if (window) SetForegroundWindow(target);
        return new Selection(rect, target, anchor!.Value);
    }

    internal static BitmapSource Read(Selection selection)
    {
        var area = selection.Area;
        void CheckTarget()
        {
            if (selection.Window != 0 &&
                (WindowBounds(selection.Window, GetSystemMetrics(0), GetSystemMetrics(1)) != area ||
                 TargetAt(selection.Point) != selection.Window))
                throw new InvalidOperationException();
        }
        Marshal.ThrowExceptionForHR(DwmFlush());
        CheckTarget();
        nint screen = GetDC(0), memory = 0, bitmap = 0;
        try
        {
            if (screen == 0 || (memory = CreateCompatibleDC(screen)) == 0 ||
                (bitmap = CreateCompatibleBitmap(screen, area.Width, area.Height)) == 0)
                throw new InvalidOperationException();
            var old = SelectObject(memory, bitmap);
            if (old == 0) throw new InvalidOperationException();
            try
            {
                const uint copyWithLayeredWindows = 0x40CC0020;
                if (!BitBlt(memory, 0, 0, area.Width, area.Height, screen, area.X, area.Y, copyWithLayeredWindows))
                    throw new Win32Exception();
            }
            finally { SelectObject(memory, old); }
            CheckTarget();
            var image = Imaging.CreateBitmapSourceFromHBitmap(bitmap, 0, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            return new FormatConvertedBitmap(image, PixelFormats.Bgr24, null, 0);
        }
        finally
        {
            if (bitmap != 0) DeleteObject(bitmap);
            if (memory != 0) DeleteDC(memory);
            if (screen != 0) ReleaseDC(0, screen);
        }
    }
}
