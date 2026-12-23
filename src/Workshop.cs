using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Windows.Shell;
using System.Windows.Threading;

namespace MaCapture;

sealed partial class Workshop
{
    internal readonly Window Bar, Main;
    readonly bool demo;
    readonly Journal log;
    readonly Archive archive;
    internal int OriginalReads => archive.OriginalReads;
    readonly WorkFiles work;
    readonly DispatcherTimer protectTimer = new() { Interval = TimeSpan.FromMilliseconds(350) };
    readonly Grid root = new();
    readonly DockPanel page = new();
    TextBlock heading = null!;
    readonly Border toast = Box(null, "#263a5b", 10, padding: 10);
    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(2400) };
    bool editing, exiting;
    Action? cancelDialog;
    IInputElement? priorFocus;
    internal bool BlockNextRender { get; set; } // Banc de recette uniquement.

    internal Workshop(bool demo, Journal log)
    {
        this.demo = demo;
        this.log = log;
        archive = new(log.DataPath);
        work = new(log.WorkPath);
        protectTimer.Tick += (_, _) => ProtectDraft();
        if (demo) records = Samples.Seed();
        string title = demo ? "Ma Capture · Démonstration" : "Ma Capture";
        var area = SystemParameters.WorkArea;
        Bar = Program.Floating(Toolbar(), 522, 64, 30, title);
        Bar.ResizeMode = ResizeMode.CanMinimize;
        Bar.WindowStartupLocation = WindowStartupLocation.Manual;
        Bar.Left = area.Left + (area.Width - Bar.Width) / 2;
        Bar.Top = area.Top - 20;
        Main = new Window
        {
            WindowStyle = WindowStyle.None,
            Title = title,
            FontFamily = new("Segoe UI"),
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = root,
            Width = Math.Min(1198, area.Width),
            Height = Math.Min(730, area.Height),
            MinWidth = 680,
            MinHeight = 440,
            UseLayoutRounding = true
        };
        WindowChrome.SetWindowChrome(Main, new WindowChrome
        {
            CaptionHeight = 0,
            ResizeBorderThickness = new(5),
            GlassFrameThickness = new(0),
            UseAeroCaptionButtons = false,
            CornerRadius = new(0)
        });
        TextOptions.SetTextFormattingMode(Main, TextFormattingMode.Display);
        root.Children.Add(page);
        toast.HorizontalAlignment = HorizontalAlignment.Center;
        toast.VerticalAlignment = Bottom;
        toast.Margin = new(12, 0, 12, 77);
        toast.Visibility = Visibility.Collapsed;
        toast.IsHitTestVisible = false;
        timer.Tick += (_, _) => { timer.Stop(); toast.Visibility = Visibility.Collapsed; };
        root.Children.Add(toast);
        foreach (var window in new[] { Main, Bar })
        {
            window.PreviewKeyDown += Keys;
            window.Closing += (_, e) =>
            {
                if (exiting) return;
                e.Cancel = true;
                if (cancelDialog != null) cancelDialog();
                else window.Dispatcher.BeginInvoke(Quit);
            };
        }
        Main.SourceInitialized += (_, _) =>
            HwndSource.FromHwnd(new WindowInteropHelper(Main).Handle).AddHook(MainBounds);
        Main.StateChanged += (_, _) =>
        {
            if (Main.WindowState != WindowState.Minimized) previousState = Main.WindowState;
            UpdateMaximize();
        };
        Main.PreviewMouseDown += (_, e) =>
        {
            // Le deuxième clic sur une confirmation ou une fiche peut tomber sur la vue qui la remplace.
            if (ignoreRepeatClick && e.ClickCount > 1) { e.Handled = true; return; }
            ignoreRepeatClick = false;
            priorFocus = Keyboard.FocusedElement as TextBox;
        };
        Main.PreviewKeyUp += (_, e) =>
        {
            priorFocus = null;
            if (altScroll && (e.Key == Key.System ? e.SystemKey : e.Key) is Key.LeftAlt or Key.RightAlt)
            {
                e.Handled = true;
                altScroll = false;
            }
        };
        Main.Deactivated += (_, _) => altScroll = false;
        Main.SizeChanged += (_, e) =>
        {
            if (page.Children.Count == 0 || e.PreviousSize.Width == 0) return;
            if (Breakpoint(e.PreviousSize.Width) == Breakpoint(e.NewSize.Width)) return;
            var input = Keyboard.FocusedElement as TextBox;
            int start = input?.SelectionStart ?? 0, length = input?.SelectionLength ?? 0;
            Render();
            if (input != null && cancelDialog == null && textInput == null)
            {
                var field = AutomationProperties.GetName(input) switch
                {
                    "Recherche" => searchField, "Titre" => titleField, "Tags" => tagsField,
                    "Commentaire" => commentField, "Description" => descriptionField, _ => null
                };
                if (field?.Focus() == true) field.Select(start, length);
            }
        };
    }

    [StructLayout(LayoutKind.Sequential)]
    struct MonitorInfo
    {
        public int Size;
        public Bounds Screen, Work;
        public int Flags;
    }
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct Bounds(int Left, int Top, int Right, int Bottom);
    [StructLayout(LayoutKind.Sequential)]
    struct MinMaxInfo
    {
        public ScreenCapture.Pixel Reserved, MaxSize, MaxPosition, MinTrack, MaxTrack;
    }

    [DllImport("user32")] static extern nint MonitorFromWindow(nint hwnd, int flags);
    [DllImport("user32", EntryPoint = "GetMonitorInfoW")] static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);
    [DllImport("user32")] static extern uint GetDpiForWindow(nint hwnd);
    [DllImport("user32")] static extern bool IsZoomed(nint hwnd);

    static bool MonitorArea(nint hwnd, out MonitorInfo info)
    {
        info = new() { Size = Marshal.SizeOf<MonitorInfo>() };
        return GetMonitorInfo(MonitorFromWindow(hwnd, 2), ref info);
    }

    // WM_GETMINMAXINFO attend la position relative au moniteur et des tailles en pixels physiques.
    internal static Int32Rect MaximizedArea(Bounds screen, Bounds work) =>
        new(work.Left - screen.Left, work.Top - screen.Top, work.Right - work.Left, work.Bottom - work.Top);

    nint MainBounds(nint hwnd, int message, nint id, nint data, ref bool handled)
    {
        if (message != 0x24 || !MonitorArea(hwnd, out var monitor)) return 0;
        var area = MaximizedArea(monitor.Screen, monitor.Work);
        var limits = Marshal.PtrToStructure<MinMaxInfo>(data);
        limits.MaxPosition = new(area.X, area.Y);
        limits.MaxSize = new(area.Width, area.Height);
        double scale = GetDpiForWindow(hwnd) / 96d;
        limits.MinTrack = new((int)Math.Ceiling(Main.MinWidth * scale), (int)Math.Ceiling(Main.MinHeight * scale));
        Marshal.StructureToPtr(limits, data, false);
        handled = true;
        return 0;
    }

    Button? maximize;
    void UpdateMaximize()
    {
        if (maximize == null) return;
        bool large = Main.WindowState == WindowState.Maximized;
        string name = large ? "Restaurer" : "Agrandir";
        maximize.Content = Icon(large ? Symbol.Restore : Symbol.Maximize, 19, "#50627e");
        maximize.ToolTip = name;
        AutomationProperties.SetName(maximize, name);
    }

    void ToggleMaximize()
    {
        long start = Stopwatch.GetTimestamp();
        bool large = Main.WindowState != WindowState.Maximized;
        if ((textInput ?? priorFocus) is TextBox { IsVisible: true } field) field.Focus();
        Main.WindowState = large ? WindowState.Maximized : WindowState.Normal;
        Main.UpdateLayout();
        var hwnd = new WindowInteropHelper(Main).Handle;
        bool ok = IsZoomed(hwnd) == large && MainShown;
        if (ok && large)
        {
            var a = root.PointToScreen(new());
            var b = root.PointToScreen(new(root.ActualWidth, root.ActualHeight));
            ok = MonitorArea(hwnd, out var m) && a.X >= m.Work.Left && a.Y >= m.Work.Top &&
                b.X <= m.Work.Right && b.Y <= m.Work.Bottom;
        }
        log.Check("fenêtre", large ? "agrandie dans la zone de travail" : "restaurée",
            ok ? "état vérifié" : "écart", ok, "changement demandé", start);
    }

    double LayoutWidth => Main.WindowState == WindowState.Maximized ? Main.ActualWidth : Main.Width;
    bool MainShown => Main.IsVisible && !ScreenCapture.IsIconic(new System.Windows.Interop.WindowInteropHelper(Main).Handle);

    int Breakpoint(double width) => editing ? width switch { <= 760 => 0, <= 1050 => 1, _ => 2 }
        : width switch { <= 700 => 0, <= 930 => 1, <= 1120 => 2, _ => 3 };

    void Keys(object sender, KeyEventArgs e)
    {
        if (e.IsRepeat && (e.Key is Key.Enter or Key.Space && Keyboard.FocusedElement is Button ||
            e.SystemKey == Key.F4 || Keyboard.Modifiers == ModifierKeys.Control && e.Key is Key.N or Key.S))
        {
            e.Handled = true;
            return;
        }
        if (e.Key == Key.F1) { Help((Window)sender); e.Handled = true; return; }
        if (sender == Bar && e.Key == Key.Escape && parked)
        {
            ReturnToMain();
            e.Handled = true;
            return;
        }
        if (cancelDialog != null)
        {
            if (e.Key == Key.Escape) { cancelDialog(); e.Handled = true; }
            return;
        }
        if (sender == Main && e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
        {
            NewCapture();
            e.Handled = true;
        }
        else if (sender == Main && editing && draft != null) EditorKeys(e);
    }

    void Quit()
    {
        if (cancelDialog != null) return;
        if (parked) ReturnToMain();
        Leave(() => { exiting = true; Application.Current.Shutdown(); });
    }

    void ActivateBar()
    {
        Bar.Show();
        // L’écran qui accueillait le bandeau a pu disparaître pendant la prise.
        if (!ScreenCapture.OnScreen(Bar))
        {
            var area = SystemParameters.WorkArea;
            Bar.Left = area.Left + (area.Width - Bar.Width) / 2;
            Bar.Top = area.Top - 20;
        }
        Bar.Activate();
        Bar.UpdateLayout();
    }

    internal void ShowBar(long start)
    {
        Load(null);
        original = null;
        source = "";
        editing = false;
        ActivateBar();
        Main.Hide();
        bool shown = Bar.IsVisible && !Main.IsVisible && Bar.ActualWidth > 0 && ScreenCapture.OnScreen(Bar);
        log.Check("bandeau", "bandeau seul", shown ? "visible" : "affichage incomplet", shown, "fenêtre créée", start);
    }

    UIElement Toolbar()
    {
        var brand = Stack(Label("Ma Capture", 13, "#254981", Heavy));
        brand.VerticalAlignment = VerticalAlignment.Center;
        if (demo) brand.Children.Add(Label("Démonstration", 10, Violet, Semi));
        else
        {
            shortcutWarning.Visibility = Visibility.Collapsed;
            brand.Children.Add(shortcutWarning);
        }
        var row = Row(Size(Row(Logo(36), brand.Pad(8)), 131, 50).Pad(1));
        row.Children[0].MouseLeftButtonDown += (_, _) => Bar.DragMove();
        void Divider() => row.Children.Add(Size(Box(null, "#d7e0eb"), 1, 32).Pad(7, 0, 7));
        Divider();
        string[] labels = [.. Modes, "Bibliothèque"];
        int[] widths = [64, 62, 58, 74];
        for (int i = 0; i < 4; i++)
        {
            if (i == 3) Divider();
            int index = i;
            bool active = i == 1;
            string color = active ? "#1566cc" : i == 3 ? "#166e55" : "#475467";
            var caption = Label(labels[i], 10, color, Semi);
            caption.TextAlignment = TextAlignment.Center;
            var button = Btn(labels[i], Stack(Icon((Symbol)((int)Symbol.Full + i), 21, color), caption.Pad(0, 4)),
                () =>
                {
                    if (parked)
                    {
                        if (index == 3 || dirty || textInput != null) ReturnToMain();
                        if (index == 3) Navigate(false);
                        else Leave(() =>
                        {
                            parked = false;
                            ShowBar(Stopwatch.GetTimestamp());
                            Capture(index);
                        });
                    }
                    else if (index == 3)
                    {
                        if (demo || !Resume(Stopwatch.GetTimestamp())) Navigate(false);
                    }
                    else if (demo) NewSample(index);
                    else Capture(index);
                }, widths[i], 50, White, active ? "#7ab2f5" : "#d9e1ec", 11);
            button.Background = active ? Fade("#e9f4ff", "#d6e9ff") : Fade(White, "#f5f8fc");
            button.ToolTip = i == 3 ? "Ouvrir la bibliothèque" : demo ? "Ouvrir une capture fictive" :
                i switch { 0 => "Capturer tout l’écran (au choix si plusieurs)", 1 => "Tracer sur l’écran voulu, jusqu’à ses bords", _ => "Capturer la fenêtre sur l’écran cliqué" };
            row.Children.Add(button.Pad(i is 1 or 2 ? 5 : 0));
        }
        Divider();
        row.Children.Add(MinimizeButton(true, 32));
        row.Children.Add(IconButton(Symbol.Close, "Fermer", Quit, 32));
        row.HorizontalAlignment = HorizontalAlignment.Center;
        var card = Box(row, White, 17, "#d5dfec");
        card.Background = Fade("#faffffff", "#faf4f8fe");
        Shadow(card, 25, 10, .25);
        return card;
    }

    // Suivre la hauteur de la référence tant que l’utilisateur ne l’a pas ajustée.
    double automaticHeight = Math.Min(730, SystemParameters.WorkArea.Height);
    void FitHeight(double desired)
    {
        if (Main.WindowState != WindowState.Normal || Main.Height != automaticHeight) return;
        double height = SystemParameters.WorkArea.Height;
        var hwnd = new WindowInteropHelper(Main).Handle;
        if (hwnd != 0 && MonitorArea(hwnd, out var monitor))
        {
            double scale = GetDpiForWindow(hwnd) / 96d;
            height = (monitor.Work.Bottom - monitor.Work.Top) / scale;
            if (Main.IsVisible)
            {
                double y = (Main.PointToScreen(new()).Y - monitor.Work.Top) / scale;
                double target = Math.Min(height, desired);
                Main.Top += Math.Clamp(y + (Main.Height - target) / 2, 0, height - target) - y;
            }
        }
        automaticHeight = Math.Min(height, desired);
        Main.Height = automaticHeight;
    }

    void NewCapture() => Leave(() => ShowBar(Stopwatch.GetTimestamp()));

    void Navigate(bool editor, Sample? target = null)
    {
        if (Main.IsVisible && editing == editor && target == null) return;
        Leave(() =>
        {
            var start = Stopwatch.GetTimestamp();
            int reads = archive.OriginalReads;
            if (target != null && !LoadRecord(target)) return;
            if (editor && draft == null && records.Count > 0 && !LoadRecord(Matches().FirstOrDefault() ?? records[0])) return;
            editing = editor;
            FitHeight(editor ? 726 : list && Matches().Length == 10 ? 861 : 730);
            toast.Visibility = Visibility.Collapsed;
            Render();
            Main.Show();
            Bar.Hide();
            Main.Activate();
            Main.UpdateLayout();
            bool visible = MainShown && !Bar.IsVisible && (target == null || draft == target) &&
                (editor ? titleField.IsVisible && (draft == null || FieldsMatch(draft)) &&
                (demo || draft == null || (picture.IsVisible && ImageShown())) : Displayed(list, Matches()));
            int loaded = archive.OriginalReads - reads;
            visible &= editor || loaded == 0;
            string destination = !editor ? "bibliothèque" : draft == null ? "éditeur vide" : $"éditeur · fiche {draft.Id}";
            log.Check("navigation", destination, visible ? $"{destination} visible · lectures PNG {loaded}" : "vue ou lectures incohérentes",
                visible, "contenu installé", start);
        });
    }

    void Render()
    {
        // Un changement de largeur peut reconstruire les colonnes pendant une saisie.
        var field = textInput == null ? null : textLayer.Children[0];
        if (field != null) textLayer.Children.Remove(field);
        RememberPosition();
        page.Children.Clear();
        page.Background = BrushOf(editing ? "#f5f6fc" : "#f7f8fd");
        void Insert(UIElement item, Dock side)
        {
            DockPanel.SetDock(item, side);
            page.Children.Add(item);
        }
        Insert(Header(), Dock.Top);
        Insert(editing ? EditorFooter() : LibraryFooter(), Dock.Bottom);
        Insert(editing ? Editor() : Library(), Dock.Left);
        if (field != null)
        {
            textLayer.Children.Add(field);
            textInput?.Focus();
        }
    }

    Border Header()
    {
        bool narrow = LayoutWidth <= (editing ? 1050 : 1120);
        Border Section(UIElement child, int width)
        {
            var b = Size(Box(child, "Transparent", edge: "#e6e8f0"), width, 0);
            b.BorderThickness = new(0, 0, 1, 0);
            return b;
        }
        var brand = Section(Row(Logo(narrow ? 38 : 47), Label("Ma Capture", narrow ? 16 : 19, "#20355c", editing ? Heavy : Bold).Pad(10)).Pad(12), narrow ? 159 : 188);
        Button Tab(string name, bool edit, Symbol icon)
        {
            bool active = edit == editing;
            string color = active ? Violet : "#33435f";
            var label = Label(name, 12, color, Bold);
            label.TextAlignment = TextAlignment.Center;
            var b = Btn(name, Stack(Icon(icon, 22, color), label.Pad(0, 3)), () => Navigate(edit), narrow ? 82 : 98, 63,
                "Transparent", active ? "#a589f5" : null, 13);
            if (active) { b.Background = Fade("#f0eaff", "#e9ddff", 65); Shadow(b, 4, 2, .11); }
            return b;
        }
        var tabs = Section(Row(Tab("Édition", true, editing ? Symbol.Pencil : Symbol.Edit),
            Tab("Bibliothèque", false, editing ? Symbol.Gallery : Symbol.Photos).Pad(4)).Pad(10), narrow ? 189 : 221);
        maximize = IconButton(Symbol.Maximize, "Agrandir", ToggleMaximize);
        UpdateMaximize();
        var tools = Row(IconButton(editing ? Symbol.Help : Symbol.Question, "Aide", () => Help(Main)),
            MinimizeButton(false, 34).Pad(7), maximize.Pad(7),
            IconButton(editing ? Symbol.Exit : Symbol.Cross, "Fermer", Quit).Pad(7)).Pad(0, 0, 14);
        if (!demo)
            tools.Children.Insert(0, ChoiceButton("ZIP", Label("ZIP", 12, Violet, Bold),
                b => Menu(b, [("Sauvegarder", () => ChooseZip(false)), ("Restaurer", () => ChooseZip(true))]),
                68, 34).Pad(0, 0, 7));
        heading = Label("", 16, "#25304e", Heavy);
        heading.SetBinding(FrameworkElement.ToolTipProperty, new System.Windows.Data.Binding("Text") { Source = heading });
        heading.Text = editing ? DraftTitle : $"Bibliothèque — {records.Count} capture{(records.Count == 1 ? "" : "s")}";
        heading.FontSize = LayoutWidth <= 930 ? 13 : editing ? 17 : 16;
        heading.FontWeight = editing ? Bold : Heavy;
        var sub = demo ? editing ? draft == null ? "Démonstration" : "800 × 500 px · Démonstration" : "Ma collection locale de démonstration"
            : editing ? draft == null ? "Aucune capture en cours" : $"{Dimensions} · {source}" : "Ma collection locale";
        var meta = Stack(heading, Label(sub, editing ? 12 : 11, "#828ca1").Pad(0, 4)).Pad(18, 0, 6);
        meta.VerticalAlignment = VerticalAlignment.Center;
        var head = Size(Box(Docked(Dock.Left, brand, tabs, Docked(Dock.Right, tools, meta)), White, edge: "#dce1ee"), 0, 74);
        head.BorderThickness = new(0, 0, 0, 1);
        head.Background = Fade(White, "#fcfcff");
        head.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ClickCount == 2) ToggleMaximize();
            else Main.DragMove();
        };
        return head;
    }

    Border Footer(UIElement state, UIElement actions, int height, bool stacked = false)
    {
        Panel content = stacked ? Stack(state, actions) : Docked(Dock.Right, actions, state);
        var footer = Size(Box(content.Pad(16, 0, 16), White, edge: "#e0e4f0"), 0, stacked ? 80 : height);
        footer.BorderThickness = new(0, 1, 0, 0);
        footer.Background = Fade(White, "#fbfbff");
        return footer;
    }

    void Notify(string message)
    {
        timer.Stop();
        var text = Label(message, 13, White);
        text.TextWrapping = TextWrapping.Wrap;
        toast.Child = text;
        toast.Visibility = Visibility.Visible;
        timer.Start();
    }

    bool ignoreRepeatClick;

    void Dialog(string title, string message, TextBox? input, params (string name, Action? apply, bool primary)[] choices)
    {
        if (cancelDialog != null) return;
        var actions = Row();
        actions.HorizontalAlignment = Right;
        var explanation = Label(message, 13, "#6d7890");
        explanation.TextWrapping = TextWrapping.Wrap;
        var body = Stack(Label(title, 15, "#263248", Bold), explanation.Pad(0, 14, 0, 14));
        if (input != null) body.Children.Add(Field(input).Pad(0, 0, 0, 12));
        body.Children.Add(actions);
        var panel = Size(Box(body, White, 16, padding: 23), 440, 0);
        panel.MinHeight = 148;
        panel.VerticalAlignment = VerticalAlignment.Center;
        Shadow(panel, 60, 20, .31);
        var overlay = Box(panel, "#88142342");
        KeyboardNavigation.SetTabNavigation(overlay, KeyboardNavigationMode.Cycle);
        KeyboardNavigation.SetControlTabNavigation(overlay, KeyboardNavigationMode.Cycle);
        KeyboardNavigation.SetDirectionalNavigation(overlay, KeyboardNavigationMode.Cycle);
        var focus = Keyboard.FocusedElement as TextBox ?? priorFocus ?? Keyboard.FocusedElement;
        if (focus is not UIElement { IsVisible: true }) focus = Keyboard.FocusedElement;
        priorFocus = null;
        UIElement? initial = input;
        void Finish(Action action)
        {
            if (!root.Children.Contains(overlay)) return;
            ignoreRepeatClick = true;
            root.Children.Remove(overlay);
            page.IsHitTestVisible = true;
            cancelDialog = null;
            if (focus != null) Keyboard.Focus(focus);
            action();
        }
        foreach (var choice in choices)
        {
            void Choose() { if (choice.apply != null) Finish(choice.apply); }
            var button = ActionButton(choice.name, Choose, choice.primary);
            if (choice.name == "Annuler") { cancelDialog = Choose; initial ??= button; }
            Available(button, choice.apply != null);
            actions.Children.Add(button.Pad(7));
        }
        page.IsHitTestVisible = false;
        root.Children.Add(overlay);
        initial?.Focus();
    }
}
