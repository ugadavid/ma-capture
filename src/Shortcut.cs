using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MaCapture;

sealed partial class Workshop
{
    const int ShortcutId = 1;
    const int HotKey = 0x0312, Destroy = 0x0002;
    [DllImport("user32", SetLastError = true)]
    static extern bool RegisterHotKey(nint window, int id, uint modifiers, uint key);
    [DllImport("user32")] static extern bool UnregisterHotKey(nint window, int id);
    [DllImport("user32")] static extern nint GetForegroundWindow();
    [DllImport("user32")] static extern bool IsWindowEnabled(nint window);
    [DllImport("user32")] static extern int GetMessageTime();

    readonly TextBlock shortcutWarning = Label("Ctrl+Alt+C inactif", 10, "#99450e", Semi);
    bool registered, parked;
    WindowState previousState = WindowState.Normal;
    int? restoreEnded;

    Button MinimizeButton(bool toolbar, int size) => IconButton(Symbol.Minimize, "Réduire", () =>
    {
        long start = Stopwatch.GetTimestamp();
        var window = toolbar ? Bar : Main;
        var before = draft;
        var field = textInput ?? priorFocus;
        if (!toolbar && field is UIElement { IsVisible: true }) field.Focus();
        window.WindowState = WindowState.Minimized;
        bool ok = ScreenCapture.IsIconic(new WindowInteropHelper(window).Handle) &&
            ReferenceEquals(before, draft);
        log.Check("réduction", toolbar ? "bandeau réduit" : editing ? "éditeur réduit" : "bibliothèque réduite",
            ok ? "IsIconic, même fiche" : "état divergent", ok, "réduction demandée", start);
    }, size);
    string shortcutStatus = "Ctrl + Alt + C est désactivé pour ce mode.";

    // Seul le point d’entrée normal réserve la combinaison, jamais le banc WPF.
    internal void RegisterShortcut()
    {
        long start = Stopwatch.GetTimestamp();
        var handle = new WindowInteropHelper(Bar).EnsureHandle();
        HwndSource.FromHwnd(handle).AddHook(ShortcutMessage);
        const uint control = 2, alt = 1, noRepeat = 0x4000;
        registered = RegisterHotKey(handle, ShortcutId, control | alt | noRepeat, 'C');
        int error = Marshal.GetLastPInvokeError();
        shortcutStatus = registered ? "Ctrl + Alt + C est actif." :
            error == 1409 ? "Ctrl + Alt + C est déjà réservé dans Windows." : "Ctrl + Alt + C est indisponible.";
        shortcutWarning.ToolTip = shortcutStatus + " Le bandeau reste utilisable.";
        shortcutWarning.Visibility = registered ? Visibility.Collapsed : Visibility.Visible;
        log.Check("réservation du raccourci", "réservation Windows", registered ? "réservé" : $"refus Windows {error}",
            registered, "réponse Windows", start);
    }

    nint ShortcutMessage(nint hwnd, int message, nint id, nint data, ref bool handled)
    {
        if (!registered) return 0;
        if (message == Destroy)
        {
            long start = Stopwatch.GetTimestamp();
            bool released = UnregisterHotKey(hwnd, ShortcutId);
            registered = false;
            log.Check("libération du raccourci", "réservation retirée", released ? "libéré" : "retrait non confirmé",
                released, "fermeture du bandeau", start);
        }
        else if (message == HotKey && id == ShortcutId)
        {
            handled = true;
            // Une restauration synchrone peut avoir retenu le message dans la file Windows.
            if (restoreEnded is int end && unchecked(GetMessageTime() - end) <= 0) return 0;
            restoreEnded = null;
            if (exiting || cancelDialog != null || archive.RestorePending || ComponentDispatcher.IsThreadModal ||
                Mouse.Captured != null || (!Bar.IsVisible && !Main.IsVisible) ||
                !IsWindowEnabled(Main.IsVisible ? new WindowInteropHelper(Main).Handle : hwnd)) return 0;

            long start = Stopwatch.GetTimestamp();
            var before = draft;
            if (Main.IsVisible)
            {
                parked = true;
                // Windows garde la réduction native si on change l’état après Hide().
                if (Main.WindowState == WindowState.Minimized) Main.WindowState = previousState;
                Main.Hide();
            }
            if (Bar.WindowState == WindowState.Minimized) Bar.WindowState = WindowState.Normal;
            ActivateBar();
            bool ok = Bar.IsVisible && Bar.ActualWidth > 0 && !ScreenCapture.IsIconic(hwnd) && ScreenCapture.OnScreen(Bar) && !Main.IsVisible &&
                GetForegroundWindow() == hwnd && ReferenceEquals(before, draft);
            log.Check("rappel du bandeau", "bandeau au premier plan, travail conservé",
                ok ? "bandeau actif, même fiche" : "rappel non confirmé", ok, "affichage demandé", start);
        }
        return 0;
    }

    void ReturnToMain()
    {
        long start = Stopwatch.GetTimestamp();
        var state = previousState;
        var focus = FocusManager.GetFocusedElement(Main);
        parked = false;
        Bar.Hide();
        Main.Show();
        Main.Activate();
        if (focus != null) Keyboard.Focus(focus);
        bool ok = MainShown && !Bar.IsVisible && Main.WindowState == state &&
            GetForegroundWindow() == new WindowInteropHelper(Main).Handle &&
            (focus == null || focus.IsKeyboardFocused);
        log.Check("retour du bandeau", "vue et focus restaurés", ok ? "vue active" : "état divergent",
            ok, "réaffichage demandé", start);
    }
}
