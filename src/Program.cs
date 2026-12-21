global using System.Diagnostics;
using System.Globalization;

namespace MaCapture;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        using var mutex = new Mutex(true, @"Local\McSkys.MaCapture", out bool first);
        if (!first) return;
        var app = Setup();
        bool demo = args.Contains("--demo");
        var profile = args.FirstOrDefault(x => x.StartsWith("--profile="))?[10..] ?? "local";
        var start = Stopwatch.GetTimestamp();
        var splash = Splash(demo && args.Contains("--preview"));
        void Launch()
        {
            var workshop = new Workshop(demo, new Journal(profile, demo));
            app.MainWindow = workshop.Bar;
            workshop.Start(start, step =>
            {
                if (step < 0) splash.Close();
                else UpdateSplash(splash, step);
            });
            if (splash.IsVisible) splash.Close();
            if (!demo) workshop.RegisterShortcut();
        }
        if (demo && args.Contains("--preview"))
        {
            splash.MouseLeftButtonUp += (_, _) => Launch();
            splash.KeyDown += (_, _) => Launch();
        }
        else splash.ContentRendered += (_, _) => Launch();
        app.Exit += (_, _) => mutex.ReleaseMutex();
        app.Run(splash);
    }

    internal static Application Setup()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/MaCapture;component/Theme.xaml", UriKind.Relative) });
        return app;
    }

    internal static Window Floating(UIElement card, int w, int h, int margin, string title)
    {
        var window = new Window
        {
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ResizeMode = ResizeMode.NoResize,
            Topmost = true,
            Width = w + margin * 2,
            Height = h + margin * 2,
            Content = new Grid { Margin = new(margin), Children = { card } },
            Title = title,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            FontFamily = new("Segoe UI")
        };
        return window;
    }

    internal static Window Splash(bool preview)
    {
        var title = Stack(Label("Ma Capture", 31, "#fafbff", Bold), Label("Trucabule", 19, "#b9c1ce").Pad(0, 3));
        var body = Stack(Row(Logo(72), Size(Box(null, "#67737e"), 1, 72).Pad(19, 0, 19), title),
            Size(Box(null, "#5a6672"), 0, 1).Pad(0, 23, 0, 19));
        void Progress(int step)
        {
            while (body.Children.Count > 2) body.Children.RemoveAt(2);
            string[] steps = ["Ouverture du catalogue...", "Vérification des images...", "Réconciliation des références...", "Préparation de l’interface..."];
            for (int i = 0; i < steps.Length; i++)
            {
                var dot = Size(Box(null, i < step ? "#55b76c" : "Transparent", 11, i < step ? "#55b76c" : "#74808e"), 22, 22);
                dot.BorderThickness = new(i < step ? 0 : 2);
                if (i == step)
                {
                    dot.BorderThickness = new(0);
                    dot.Child = new System.Windows.Shapes.Path { Data = Geometry.Parse("M5 19 A10 10 0 1 1 20 15"), StrokeThickness = 2, Stroke = BrushOf("#69a4f5") };
                }
                body.Children.Add(Row(dot, Label(steps[i], 15, i == step ? White : "#bac2ce", i == step ? Heavy : null).Pad(14)).Pad(0, i == 0 ? 0 : 13));
            }
            int percent = preview ? 52 : 25 * step;
            var fill = Size(Box(null, "#75aaf6", 6), 4.19 * percent, 11);
            if (step == 0) fill.Visibility = Visibility.Hidden;
            fill.HorizontalAlignment = Left;
            body.Children.Add(Box(fill, "#4c5a6b", 6).Pad(0, 30));
            body.Children.Add(Docked(Dock.Right, Label($"{percent} %", 15, White), Label("Chargement en cours", 15, White, Bold)).Pad(0, 9));
            var note = Row(Icon(Symbol.Info, 18, "#c2cad6"), Label("Vérification des données locales au démarrage.", 12, "#c2cad6").Pad(8));
            if (preview) note.Children.Add(Label("Aperçu · clic pour sortir", 11, "#89caff", Bold).Pad(16));
            body.Children.Add(note.Pad(0, 24));
        }
        Progress(preview ? 2 : 0);
        var card = Box(body.Pad(32, 28, 32), White, 16, "#646f7b");
        card.Background = Fade("#343d47", "#222a34", 55);
        Shadow(card, 48, 18, .32);
        var win = Floating(card, 485, 410, 50, preview ? "Ma Capture · Prévisualisation fictive" : "Ma Capture");
        win.Tag = (Action<int>)Progress;
        win.Closed += (_, _) => { if (Application.Current.MainWindow == win) Application.Current.Shutdown(); };
        return win;
    }

    internal static void UpdateSplash(Window splash, int step)
    {
        ((Action<int>)splash.Tag)(step);
        splash.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Loaded);
    }
}
