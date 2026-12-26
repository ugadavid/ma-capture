using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MaCapture;

static partial class Recette
{
    static readonly string Output = Path.GetFullPath("tests/obj/recette");
    static Window window;
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("OK " + name);
    }
    static void Layout()
    {
        window.UpdateLayout();
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle, CancellationToken.None, TimeSpan.FromSeconds(10));
        window.UpdateLayout();
    }
    static IEnumerable<T> Find<T>(DependencyObject d) where T : FrameworkElement
    {
        if (d is T t && t.IsVisible) yield return t;
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
            foreach (var child in Find<T>(VisualTreeHelper.GetChild(d, i))) yield return child;
    }
    static IEnumerable<T> All<T>() where T : FrameworkElement => Find<T>(window);
    static string Name(DependencyObject d) => AutomationProperties.GetName(d);
    static bool Has(string text) => All<TextBlock>().Any(x => x.Text == text);
    static TextBox Field(string name) => All<TextBox>().Single(x => Name(x) == name);
    static void Click(string name)
    {
        var b = All<Button>().FirstOrDefault(x => Name(x) == name && x.IsEnabled && x.IsHitTestVisible)
            ?? throw new Exception("Introuvable " + name);
        b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Layout();
    }

    // Rendu WPF de la zone cliente de la fenêtre ouverte. Aucun pixel du bureau.
    static void Proof(string name)
    {
        Layout();
        var view = (FrameworkElement)window.Content;
        if (name is "G01" or "G02") view = (FrameworkElement)((Grid)view).Children[0];
        int w = (int)view.ActualWidth, h = (int)view.ActualHeight;
        var image = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        image.Render(view);
        Save(name, image);
        Console.WriteLine($"{name} {w} × {h}, DPI fenêtre {VisualTreeHelper.GetDpi(window).PixelsPerInchX}");
        if (!name.StartsWith("G")) return;
        var reference = Directory.GetFiles("docs/graphisme", "0*.png").Single(p => Path.GetFileName(p) == name[1..3] + "-" + (name switch
        {
            "G01" => "splash",
            "G02" => "bandeau",
            "G03" => "editeur",
            "G03P" => "editeur-popup",
            "G04" => "bibliotheque-mosaique",
            _ => "bibliotheque-liste"
        }) + ".png");
        var png = new BitmapImage(new Uri(Path.GetFullPath(reference)));
        var crop = new CroppedBitmap(png, new Int32Rect(name switch { "G01" => 718, "G02" => 699, _ => 361 }, name switch { "G01" => 143, "G02" => 75, _ => 65 }, w, h));
        var pair = new DrawingVisual();
        using (var dc = pair.RenderOpen())
        {
            dc.DrawRectangle(Brushes.LightGray, null, new Rect(0, 0, w * 2 + 12, h));
            dc.DrawImage(crop, new Rect(0, 0, w, h));
            dc.DrawImage(image, new Rect(w + 12, 0, w, h));
        }
        var comparison = new RenderTargetBitmap(w * 2 + 12, h, 96, 96, PixelFormats.Pbgra32);
        comparison.Render(pair);
        Save(name + "-comparaison", comparison);
    }
    static void Save(string name, BitmapSource image)
    {
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(image));
        using var file = File.Create(Path.Combine(Output, name + ".png"));
        png.Save(file);
    }

    static void KeyPress(Key key)
    {
        var source = PresentationSource.FromVisual(window);
        window.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, Environment.TickCount, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
        Layout();
    }

    static void TestHelp()
    {
        var editor = window;
        var field = Field("Titre");
        field.Focus();
        field.CaretIndex = 3;
        editor.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () =>
        {
            window = Application.Current.Windows.OfType<Window>().Single(w => w.IsVisible && w.Title.EndsWith("Aide"));
            window.Width = 400;
            Layout();
            Check(Has("Présentation"), "présentation");
            KeyPress(Key.D2);
            Check(Has("Raccourcis") && All<TextBlock>().Any(x => x.Text.Contains("Ctrl + molette") && x.Text.Contains("Alt + molette")), "raccourcis");
            KeyPress(Key.NumPad3);
            Check(All<TextBlock>().Any(x => x.Text.Contains(Journal.Version) && x.Text.Contains(Journal.Revision)), "version et révision");
            KeyPress(Key.D4);
            Check(Has("Outils") && All<TextBlock>().Any(x => x.Text.Contains("Apache 2.0")), "outils et licences");
            Click("Quelque chose n’a pas fonctionné");
            var exact = Field("Contenu exact");
            string original = exact.Text;
            Check(original.Contains("session"), "traces figées");
            Field("Attendu").Text = "Attendu MC-PRIVE";
            Field("Constat").Text = "Constat MC-PRIVE";
            var include = All<CheckBox>().Single();
            include.IsChecked = false;
            Check(exact.Text.Contains("Attendu MC-PRIVE") && !exact.Text.Contains("session"), "retrait des traces");
            include.IsChecked = true;
            Check(exact.Text.Split("Traces avant").Last() == original.Split("Traces avant").Last(), "mêmes événements après saisie");
            Click("Annuler");
            Check(Has("Outils"), "signalement annulé");
            KeyPress(Key.D1);
            Proof("aide-etroite");
            KeyPress(Key.Escape);
            window = editor;
        });
        KeyPress(Key.F1);
        Check(field.IsKeyboardFocused && field.CaretIndex == 3 && field.Text == "Mon Bureau — Commandes", "retour F1");
    }

    static void TestDisplays()
    {
        ScreenCapture.Display left = new(1, new(-1920, -180, 1920, 1080), 1.25);
        ScreenCapture.Display center = new(2, new(0, 0, 1920, 1080), 1);
        ScreenCapture.Display right = new(3, new(1920, -840, 1080, 1920), 1.5);
        ScreenCapture.Display[] screens = [left, center, right];
        Check(ScreenCapture.At(screens, new(-1, 0)) == left && ScreenCapture.At(screens, new(0, 0)) == center &&
            ScreenCapture.At(screens, new(1920, -840)) == right && ScreenCapture.At(screens, new(1919, -1)) == null &&
            ScreenCapture.At(screens, new(-1, 900)) == null, "raccords, portrait et vides");

        // Mires indépendantes de la recherche d'écran. Même taille, autre couleur.
        static int ReadMark(Int32Rect area) => area.X switch { < 0 => 0x08786d, < 1920 => 0x60429e, _ => 0xc36628 };
        foreach (var (screen, color, width) in new[] { (left, 0x08786d, 240), (center, 0x60429e, 300), (right, 0xc36628, 200) })
        {
            var r = screen.Area;
            int bar = (int)(48 * screen.Scale);
            int x = screen == left ? bar : 0, y = screen == right ? bar : 0;
            var max = Workshop.MaximizedArea(new(r.X, r.Y, r.X + r.Width, r.Y + r.Height),
                new(r.X + x, r.Y + y, r.X + r.Width, r.Y + r.Height - (screen == center ? bar : 0)));
            Check(max == new Int32Rect(x, y, r.Width - x, r.Height - bar + x),
                $"zone de travail, écran {r.X},{r.Y} à {screen.Scale:P0}");
            ScreenCapture.Pixel a = new(r.X, r.Y), b = new(r.X + r.Width - 1, r.Y + r.Height - 1);
            Check(ScreenCapture.At(screens, b) == screen && screen.Region(a, b) == r && screen.Region(b, a) == r &&
                screen.Region(a, a).IsEmpty, $"bords et deux sens {screen.Scale:P0}");
            var rect = screen.Region(new(r.X + 150, r.Y + 150), new(r.X + 450, r.Y + 450));
            Check(screen.Frame(rect) == new Rect(width / 2, width / 2, width, width), "cadre WPF local");
            ScreenCapture.Pixel p = new(r.X + 150, r.Y + 150);
            Int32Rect bounds = new(r.X + 90, r.Y + 40, 350, 240);
            for (int mode = 0; mode < 3; mode++)
            {
                var active = ScreenCapture.At(screens, p).Value;
                var zone = active.Zone(mode, p, new(p.X + 300, p.Y + 300), bounds);
                var read = new ScreenCapture.Selection(screens, p, zone, mode == 2 ? 42 : 0);
                var actual = read.Validate(screens, 42, bounds);
                var expected = mode == 0 ? r : mode == 1 ? new Int32Rect(p.X, p.Y, 300, 300) : bounds;
                Check(actual == expected && ReadMark(actual) == color, $"lecture synthétique {actual} mire {color:X}");
            }
        }
        Check(left.Region(new(-80, -70), new(95, 60)) == new Int32Rect(-80, -70, 80, 130) &&
            center.Region(new(192, 230), new(-70, -35)) == new Int32Rect(0, 0, 192, 230), "débordement borné");
        Int32Rect spanning = new(-300, -10, 800, 360);
        Check(left.Clip(spanning) == new Int32Rect(-300, -10, 300, 360) &&
            center.Clip(spanning) == new Int32Rect(0, 0, 500, 350), "fenêtre à cheval");
        var pick = new ScreenCapture.Selection(screens, new(-50, 25), left.Clip(spanning), 42);
        foreach (var invalid in new Action[] {
            () => pick.Validate(screens, 0, default), () => pick.Validate(screens, 43, spanning),
            () => pick.Validate([center, right], 42, spanning), () => pick.Validate(screens, 42, center.Area) })
        {
            try { invalid(); throw new Exception("lecture indue"); }
            catch (ScreenCapture.CaptureFailure) { Check(true, "cible refusée avant lecture"); }
        }
        Check(pick.Validate(screens, 42, spanning) == new Int32Rect(-300, -10, 300, 360), "prise suivante");
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args is ["--bas001-deplacement"])
        {
            Environment.ExitCode = MovingWindow();
            return;
        }
        if (args is ["--jeu64", var profile])
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(profile, @"\A(?:dot|codex)-[a-z0-9_-]{1,25}\z"))
                throw new ArgumentException("Nom de profil de recette attendu");
            var seed = new Journal(profile, false);
            Check(!Directory.Exists(seed.DataPath) && !Directory.Exists(Path.GetDirectoryName(seed.DirectoryPath)),
                "profil de recette inédit " + profile);
            SeedLibrary(seed);
            return;
        }
        if (args.FirstOrDefault() == "--zip")
        {
            TestZip(args);
            return;
        }
        if (args.FirstOrDefault() == "--reprise")
        {
            TestRecovery(args);
            return;
        }
        Directory.CreateDirectory(Output);
        TestDisplays();
        TestBas001();
        var pixel = BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgr24, null, new byte[] { 10, 20, 30 }, 3);
        var path = Path.Combine(Output, Path.GetRandomFileName());
        var png = WorkingPng.Protect(path, pixel);
        try { WorkingPng.Protect(path, pixel); throw new Exception("écrasement"); }
        catch (IOException) { Check(png.Unchanged(path), "création exclusive"); }
        try
        {
            WorkingPng.Open(path, BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgr24, null, new byte[] { 10, 20, 31 }, 3));
            throw new Exception("écart silencieux");
        }
        catch (InvalidDataException) { Check(true, "écart d’un canal détecté après décodage"); }
        png.Discard(path);
        var app = MaCapture.Program.Setup();
        window = MaCapture.Program.Splash(true);
        window.Show();
        Proof("G01");
        window.Hide();
        bool compareZip = args.FirstOrDefault() == "--comparaison-zip";
        bool compareShortcut = args.FirstOrDefault() == "--comparaison-raccourci";
        var log = new Journal(compareShortcut ? "codex-mc013" : compareZip ? "codex-mc012" : "temoin", true, Output);
        var workshop = new Workshop(true, log);
        window = workshop.Bar;
        workshop.ShowBar(Stopwatch.GetTimestamp());
        Layout();
        Click("Bibliothèque");
        window = workshop.Main;
        Layout();
        Check(window.IsVisible && !workshop.Bar.IsVisible, "navigation");
        Proof("G04");
        window.Width = 680;
        Proof("mosaique-680");
        window.Width = 1198;
        Layout();
        string[] Titles() => All<Button>().Select(Name).Where(n => n.StartsWith("Ouvrir ")).Distinct().ToArray();
        int Stars() => All<Button>().Count(x => Name(x) == "Retirer des favoris");
        Check(Titles().Length == 10 && Stars() == 3, "10 fiches et 3 favoris");
        Field("Recherche").Text = "Glencoe";
        Layout();
        Check(Titles().SequenceEqual(new[] { "Ouvrir Voyage — Glencoe" }), "recherche");
        Field("Recherche").Text = "";
        Layout();
        Click("À classer");
        Check(Titles().Length == 1, "1 à classer");
        Click("Toutes les captures");
        Click("Liste");
        if (SystemParameters.WorkArea.Height < 861) window.Height = 861;
        Proof("G05");
        window.Width = 680;
        Proof("liste-680");
        window.Width = 1198;
        Layout();
        Check(!All<ScrollViewer>().Any(x => x.ScrollableHeight > 0), "liste de référence sans défilement");
        Check(Titles().Length == 10, "liste complète");
        void SortBy(string label)
        {
            Click("Tri");
            var option = PresentationSource.CurrentSources.OfType<PresentationSource>()
                .Where(s => s.RootVisual != null).SelectMany(s => Find<Button>(s.RootVisual))
                .Single(b => Name(b) == label);
            option.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Layout();
        }
        SortBy("Date (ancien)");
        Check(Titles()[0] == "Ouvrir Architecture REPLI4C", "tri ancien en démonstration");
        Click(Titles()[0]);
        Check(Field("Description").Text == "Schéma documentaire", "première ligne après tri");
        Click("Bibliothèque");
        SortBy("Date (récent)");
        Click("Édition");
        Check(Field("Description").Text == "Schéma documentaire", "fiche active conservée après nouveau tri");
        Click("Bibliothèque");
        Click("Mosaïque");
        Click("Interface");
        Click("Retirer des favoris");
        string[] witnesses = ["Ouvrir Mon Bureau — Commandes", "Ouvrir Ma Médiathèque"];
        Check(Titles().SequenceEqual(witnesses) && Stars() == 1, "mosaïque filtrée");
        workshop.BlockNextRender = true;
        Click("Liste");
        Check(Has("2 résultats · Vue mosaïque · Démonstration interactive") && Titles().SequenceEqual(witnesses) &&
            Has("Changement de vue impossible. La vue précédente est conservée."), "panne silencieuse détectée");
        Proof("panne");
        Click("Liste");
        Check(Has("2 résultats · Vue liste · Démonstration interactive") && Titles().SequenceEqual(witnesses) &&
            All<Button>().Select(Name).Where(x => x.EndsWith("aux favoris") || x.EndsWith("des favoris"))
            .SequenceEqual(new[] { "Ajouter aux favoris", "Retirer des favoris" }), "liste filtrée, ordre et étoiles");
        Proof("filtre");
        Check(!Has("Changement de vue impossible. La vue précédente est conservée."), "fin du message après réessai");
        Click(witnesses[0]);
        if (window.Height != 726) window.Height = 726;
        Layout();
        Click("Infos");
        Check(Has("14/11/2026 21:10"), "date du témoin");
        Click("Documentation");
        Click("Zoom avant");
        Check(Has("101 %"), "agrandissement depuis la vue adaptée");
        Click("Taille réelle (100 %)");
        Check(Has("100 %"), "taille réelle");
        Click("Adapter");
        Check(Has("81 %"), "retour au zoom initial");
        TestHelp();
        foreach (string choice in new[] { "Annuler", "Ne pas enregistrer", "Enregistrer" })
        {
            Field("Titre").Text = "Témoin MC-PRIVE";
            Click("Bibliothèque");
            Click(choice);
            if (choice == "Annuler")
                Check(Field("Titre").Text == "Témoin MC-PRIVE" && Has("Modifications non enregistrées"), "annulation préservée");
            else
            {
                var wanted = choice == "Enregistrer" ? "Témoin MC-PRIVE" : "Mon Bureau — Commandes";
                Click("Ouvrir " + wanted);
                Check(Field("Titre").Text == wanted && Has("Capture enregistrée"), choice);
            }
        }
        Click("Bibliothèque");
        Click("Nouvelle capture");
        window = workshop.Bar;
        Layout();
        Click("Rectangle");
        window = workshop.Main;
        Layout();
        Field("Titre").Text = "Capture 2026-11-15 09-13-33";
        // Attendre la disparition de la notification transitoire de simulation.
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.6) };
        var frame = new DispatcherFrame();
        timer.Tick += (_, _) => { timer.Stop(); frame.Continue = false; };
        timer.Start();
        Dispatcher.PushFrame(frame);
        Proof("G03");
        Field("Description").Text = "hhh";
        Click("Bibliothèque");
        Proof("G03P");
        if (compareZip) { app.Shutdown(); return; }
        Click("Annuler");
        window.Width = 800;
        window.Height = 540;
        Proof("etroit");
        window.Width = 680;
        Proof("edition-etroite");
        Click("Bibliothèque");
        Proof("popup-etroite");
        Click("Ne pas enregistrer");
        Click("Nouvelle capture");
        window = workshop.Bar;
        window.Hide();

        var normal = new Workshop(false, new Journal(compareShortcut ? "codex-mc013" : "vide-mc008", false, Output));
        normal.ShowBar(Stopwatch.GetTimestamp());
        window = normal.Bar;
        Proof("G02");
        if (compareShortcut) { app.Shutdown(); return; }
        var area = SystemParameters.WorkArea;
        Check(Math.Abs(window.Left + window.Width / 2 - area.Left - area.Width / 2) <= 1 && Math.Abs(window.Top + 30 - area.Top - 10) <= 1, "bandeau centré en haut");
        Click("Bibliothèque");
        window = normal.Main;
        Layout();
        Click("Liste");
        Check(Has("Aucune capture dans la bibliothèque.") && Titles().Length == 0, "liste vide");
        Click("Édition");
        Check(Has("Aucune capture en cours") && !Field("Titre").IsEnabled, "édition vide");
        Proof("vide");
        Click("Nouvelle capture");
        Check(normal.Bar.IsVisible && !window.IsVisible, "retour bandeau");
        normal.Bar.Hide();
        TestLibrary();
        TestExport();
        var lines = log.Read().Split(Environment.NewLine).Select(s => JsonDocument.Parse(s).RootElement).ToArray();
        var last = lines[0].GetProperty("session").GetString();
        var events = lines.Where(e => e.GetProperty("session").GetString() == last).ToArray();
        foreach (string result in new[] { "success", "cancelled", "error" })
            Check(events.Any(e => e.GetProperty("result").GetString() == result), result);
        Check(events.Count(e => e.GetProperty("result").GetString() == "error") == 1 && !log.Read().Contains("MC-PRIVE"), "seule erreur injectée");
        var failed = new Journal("repli", true, Path.Combine(Output, "G01.png"));
        for (int i = 0; i < 260; i++) failed.Check("test", "test", "test", true, "test", Stopwatch.GetTimestamp());
        Check(failed.Degraded && failed.Read().Split(Environment.NewLine).Length == 256, "tampon borné");
        Check(events.Any(e => e.GetProperty("action").GetString() == "annulation signalement" && e.GetProperty("result").GetString() == "cancelled"), "trace annulation signalement");
        Environment.SetEnvironmentVariable("MC_LOG_FILE_KB", "1");
        Environment.SetEnvironmentVariable("MC_LOG_TOTAL_KB", "3");
        var rotated = new Journal("rotation", true, Output);
        for (int i = 0; i < 10; i++) rotated.Check("rotation", "test", "test", true, "test", Stopwatch.GetTimestamp());
        var files = new DirectoryInfo(rotated.DirectoryPath).GetFiles("*.jsonl");
        Check(!rotated.Degraded && files.Length > 1 && files.Sum(f => f.Length) <= 3072 && files.All(f => f.Length <= 1024), "rotation et plafond");
        app.Shutdown();
    }
}
