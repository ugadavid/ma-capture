using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace MaCapture;

// La sélection et BitBlt utilisent les pixels physiques du bureau étendu.
// Seul le dessin du cadre WPF est en unités indépendantes de la résolution.
static class ScreenCapture
{
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct Pixel(int X, int Y);
    [StructLayout(LayoutKind.Sequential)]
    readonly record struct Bounds(int Left, int Top, int Right, int Bottom);

    delegate bool MonitorCallback(nint handle, nint dc, ref Bounds bounds, nint data);
    [DllImport("user32")] static extern bool EnumDisplayMonitors(nint dc, nint clip, MonitorCallback callback, nint data);
    [DllImport("shcore")] static extern int GetDpiForMonitor(nint handle, int type, out uint x, out uint y);
    [DllImport("user32")] static extern nint GetThreadDpiAwarenessContext();
    [DllImport("user32")] static extern bool AreDpiAwarenessContextsEqual(nint a, nint b);
    [DllImport("user32")] static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int w, int h, int flags);
    [DllImport("user32")] static extern bool GetWindowRect(nint hwnd, out Bounds bounds);
    [DllImport("user32")] static extern nint MonitorFromPoint(Pixel point, int flags);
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

    internal static bool OnScreen(Window window) =>
        GetWindowRect(new WindowInteropHelper(window).Handle, out var r) &&
        MonitorFromPoint(new((r.Left + r.Right) / 2, (r.Top + r.Bottom) / 2), 0) != 0;

    internal sealed class CaptureFailure(string reason) : Exception(reason);
    internal readonly record struct Display(nint Handle, Int32Rect Area, double Scale)
    {
        internal bool Contains(Pixel p) => p.X >= Area.X && p.X < Area.X + Area.Width &&
            p.Y >= Area.Y && p.Y < Area.Y + Area.Height;

        internal Rect Frame(Int32Rect r) => new((r.X - Area.X) / Scale, (r.Y - Area.Y) / Scale,
            r.Width / Scale, r.Height / Scale);

        internal Int32Rect Zone(int mode, Pixel start, Pixel end, Int32Rect bounds) => mode switch
        {
            0 => Area,
            2 => Clip(bounds),
            _ => Region(start, end)
        };

        internal Int32Rect Clip(Int32Rect r)
        {
            int x = Math.Max(Area.X, r.X), y = Math.Max(Area.Y, r.Y);
            int w = Math.Min(Area.X + Area.Width, r.X + r.Width) - x;
            int h = Math.Min(Area.Y + Area.Height, r.Y + r.Height) - y;
            return w > 0 && h > 0 ? new(x, y, w, h) : Int32Rect.Empty;
        }

        internal Int32Rect Region(Pixel a, Pixel b)
        {
            if (!Contains(a)) return Int32Rect.Empty;
            int left = Math.Max(Area.X, Math.Min(a.X, b.X));
            int top = Math.Max(Area.Y, Math.Min(a.Y, b.Y));
            int right = Math.Min(Area.X + Area.Width, Math.Max(a.X, b.X));
            int bottom = Math.Min(Area.Y + Area.Height, Math.Max(a.Y, b.Y));
            if (right <= left || bottom <= top) return Int32Rect.Empty;
            // Le pointeur s'arrête sur le dernier pixel, pas au-delà.
            if (right == Area.X + Area.Width - 1) right++;
            if (bottom == Area.Y + Area.Height - 1) bottom++;
            return new(left, top, right - left, bottom - top);
        }
    }

    const string Changed = "La configuration des écrans a changé.";
    const string Lost = "La sélection a perdu le focus ou le pointeur.";
    const string Gone = "La fenêtre a disparu, a bougé ou est masquée.";
    internal static Display[] Displays()
    {
        if (!AreDpiAwarenessContextsEqual(GetThreadDpiAwarenessContext(), -4))
            throw new CaptureFailure("Le mode DPI par écran est indisponible.");
        var screens = new List<Display>();
        bool failed = false;
        bool Add(nint handle, nint dc, ref Bounds r, nint data)
        {
            if (GetDpiForMonitor(handle, 0, out uint dpi, out _) != 0 || dpi == 0)
            {
                failed = true;
                return false;
            }
            screens.Add(new(handle, new(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top), dpi / 96d));
            return true;
        }
        if (!EnumDisplayMonitors(0, 0, Add, 0) || failed || screens.Count == 0)
            throw new CaptureFailure("Impossible de déterminer les écrans actifs.");
        return screens.OrderBy(s => s.Handle).ToArray();
    }

    internal static Display? At(Display[] screens, Pixel p)
    {
        foreach (var screen in screens)
            if (screen.Contains(p)) return screen;
        return null;
    }

    static Int32Rect WindowBounds(nint target)
    {
        // DWMWA_EXTENDED_FRAME_BOUNDS exclut la marge invisible de redimensionnement.
        if (target == 0 || !IsWindowVisible(target) || IsIconic(target) ||
            DwmGetWindowAttribute(target, 9, out var r, Marshal.SizeOf<Bounds>()) != 0 ||
            r.Right <= r.Left || r.Bottom <= r.Top) return Int32Rect.Empty;
        return new(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
    }

    static nint TargetAt(Pixel p) => GetAncestor(WindowFromPoint(p), 2); // GA_ROOT

    internal readonly record struct Selection(Display[] Screens, Pixel Point, Int32Rect Area, nint Window = 0)
    {
        internal Int32Rect Validate(Display[] current, nint target, Int32Rect bounds)
        {
            if (!Screens.SequenceEqual(current)) throw new CaptureFailure(Changed);
            var screen = At(current, Point);
            if (screen == null || Area.IsEmpty || screen.Value.Clip(Area) != Area)
                throw new CaptureFailure("Zone vide ou hors écran.");
            if (Window != 0 && (Window != target || screen.Value.Clip(bounds) != Area))
                throw new CaptureFailure(Gone);
            return Area;
        }
    }

    internal static Selection? Select(int mode)
    {
        var screens = Displays();
        if (mode == 0 && screens.Length == 1)
        {
            var r = screens[0].Area;
            return new(screens, new(r.X, r.Y), r);
        }
        return new Picker(screens, mode).Run();
    }

    // Une seule boucle de sélection. ShowDialog désactiverait les autres écrans.
    sealed class Picker(Display[] screens, int mode)
    {
        readonly Dictionary<Display, (Window Overlay, Border Border, nint Handle)> layers = new();
        readonly System.Windows.Threading.DispatcherFrame loop = new();
        Pixel? anchor;
        nint target;
        Int32Rect initialFrame;
        Selection? result;
        string? failure;
        bool ready;

        nint Underneath(Display screen, Pixel p)
        {
            const int extended = -20, transparent = 0x20;
            var handle = layers[screen].Handle;
            int style = GetStyle(handle, extended);
            SetStyle(handle, extended, style | transparent);
            try
            {
                var hit = TargetAt(p);
                return hit == handle ? 0 : hit;
            }
            finally { SetStyle(handle, extended, style); }
        }

        void Finish(string? reason = null)
        {
            if (!loop.Continue) return;
            failure = reason;
            loop.Continue = false;
        }

        void Update(bool confirm = false)
        {
            if (!ready || !loop.Continue) return;
            if (!GetCursorPos(out var p)) { Finish(Lost); return; }
            var point = anchor ?? p;
            var active = At(screens, point);
            foreach (var layer in layers.Values) layer.Border.Visibility = Visibility.Hidden;
            if (active is not Display screen)
            {
                if (confirm) Finish("Pointeur hors écran.");
                return;
            }
            var handle = mode == 2 ? anchor == null ? Underneath(screen, p) : target : 0;
            var area = screen.Zone(mode, point, p, handle == 0 ? default : WindowBounds(handle));
            if (confirm)
            {
                if (mode == 2 && (area.IsEmpty || area != initialFrame || !screen.Contains(p) || Underneath(screen, p) != handle))
                    Finish(Gone);
                else if (area.IsEmpty || (mode == 0 && !screen.Contains(p))) Finish("Zone vide ou hors écran.");
                else { result = new(screens, point, area, handle); Finish(); }
                return;
            }
            if (area.IsEmpty) return;
            var box = screen.Frame(area);
            var border = layers[screen].Border;
            Canvas.SetLeft(border, box.X);
            Canvas.SetTop(border, box.Y);
            border.Width = box.Width;
            border.Height = box.Height;
            border.Visibility = Visibility.Visible;
        }

        void Open(Display screen)
        {
            var canvas = new Canvas { Background = BrushOf("#28142342") };
            var border = Box(null, "#1579baff", 0, "#56b1ff");
            border.BorderThickness = new(2);
            canvas.Children.Add(border);
            string prompt = mode switch { 0 => "Clique sur l’écran à capturer", 2 => "Clique sur une fenêtre", _ => "Trace un rectangle" };
            var hint = Box(Label(prompt + "   ·   Échap pour annuler", 13, White, Semi), "#ed263a5b", 10, padding: 11);
            hint.VerticalAlignment = Top;
            hint.HorizontalAlignment = HorizontalAlignment.Center;
            var overlay = new Window
            {
                Title = "Ma Capture · Sélection", Topmost = true, WindowStyle = WindowStyle.None,
                AllowsTransparency = true, Background = Brushes.Transparent, ShowInTaskbar = false,
                ResizeMode = ResizeMode.NoResize, Cursor = Cursors.Cross, ShowActivated = false,
                Width = 1, Height = 1,
                Content = new Grid { Children = { canvas, hint.Pad(0, 18) } }
            };
            var handle = new WindowInteropHelper(overlay).EnsureHandle();
            layers.Add(screen, (overlay, border, handle));
            var r = screen.Area;
            overlay.Show();
            // Le premier déplacement change éventuellement le DPI et donc la taille suggérée par WPF.
            const int noActivate = 0x10;
            if (!SetWindowPos(handle, -1, r.X, r.Y, 1, 1, noActivate) ||
                !SetWindowPos(handle, -1, r.X, r.Y, r.Width, r.Height, noActivate))
                throw new CaptureFailure("Impossible de positionner le calque de sélection.");
            overlay.UpdateLayout();
            if (!GetWindowRect(handle, out var rect) || rect != new Bounds(r.X, r.Y, r.X + r.Width, r.Y + r.Height) ||
                VisualTreeHelper.GetDpi(overlay).DpiScaleX != screen.Scale) throw new CaptureFailure(Changed);
            HwndSource.FromHwnd(handle).AddHook(OnMessage);
            overlay.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) Finish(); };
            overlay.MouseRightButtonUp += (_, _) => Finish();
            overlay.Deactivated += (_, _) => overlay.Dispatcher.BeginInvoke(() =>
            {
                if (ready && !layers.Values.Any(x => x.Overlay.IsActive)) Finish(Lost);
            });
            overlay.Closing += (_, _) => Finish(Lost);
            overlay.LostMouseCapture += (_, _) => { if (anchor != null) Finish(Lost); };
            overlay.MouseLeftButtonDown += (_, _) =>
            {
                if (!GetCursorPos(out var p) || !screen.Contains(p) || !overlay.CaptureMouse()) { Finish(Lost); return; }
                anchor = p;
                if (mode == 2)
                {
                    target = Underneath(screen, p);
                    initialFrame = screen.Clip(WindowBounds(target));
                }
                Update();
            };
            overlay.MouseMove += (_, _) => Update();
            overlay.MouseLeftButtonUp += (_, _) => { if (anchor == null) Finish(Lost); else Update(true); };
        }

        nint OnMessage(nint hwnd, int message, nint w, nint l, ref bool handled)
        {
            if (message is 0x007e or 0x02e0) Finish(Changed); // WM_DISPLAYCHANGE, WM_DPICHANGED
            return 0;
        }

        internal Selection? Run()
        {
            try
            {
                foreach (var screen in screens) Open(screen);
                ready = true;
                if (!layers.Values.First().Overlay.Activate()) throw new CaptureFailure(Lost);
                Update();
                System.Windows.Threading.Dispatcher.PushFrame(loop);
            }
            finally
            {
                ready = false;
                foreach (var layer in layers.Values) layer.Overlay.Close();
            }
            if (failure != null) throw new CaptureFailure(failure);
            if (result is { Window: not 0 } selected) SetForegroundWindow(selected.Window);
            return result;
        }
    }

    internal static BitmapSource Read(Selection selection, Action validated)
    {
        Int32Rect CheckTarget() => selection.Window == 0 ? selection.Validate(Displays(), 0, default) :
            selection.Validate(Displays(), TargetAt(selection.Point), WindowBounds(selection.Window));
        Marshal.ThrowExceptionForHR(DwmFlush());
        var area = CheckTarget();
        validated();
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
