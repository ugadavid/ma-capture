using System.IO;
using System.Windows.Media.Imaging;

namespace MaCapture;

sealed partial class Workshop
{
    static readonly string[] Modes = ["Plein écran", "Rectangle", "Fenêtre"];
    WorkingPng? original;
    string source = "";
    string Dimensions => original == null ? "800 × 500 px" :
        $"{original.Image.PixelWidth} × {original.Image.PixelHeight} px";

    internal void Start(long start)
    {
        if (demo || !Resume(start)) ShowBar(start);
    }

    bool Resume(long start)
    {
        try
        {
            var pending = WorkingPng.Open(log.WorkPath);
            if (pending == null) return false;
            OpenImage(pending, File.GetLastWriteTime(log.WorkPath), "PNG provisoire", start);
            ConfirmDiscard(() => ShowBar(Stopwatch.GetTimestamp()), true);
        }
        catch (Exception ex)
        {
            log.Check("reprise", "PNG lisible", "lecture impossible", false, "contrôle demandé", start, cause: ex);
            CaptureError("Impossible de lire le PNG provisoire. Aucune nouvelle prise ne peut le remplacer.");
        }
        return true;
    }

    void Capture(int mode)
    {
        long start = Stopwatch.GetTimestamp();
        if (Resume(start)) return;
        string action = "capture " + Modes[mode];
        Bar.Hide();
        string stage = "bandeau masqué";
        try
        {
            var area = ScreenCapture.Select(mode);
            if (area == null)
            {
                ShowBar(start);
                bool ok = Bar.IsVisible && !Main.IsVisible && draft == null && WorkingPng.Open(log.WorkPath) == null;
                log.Check(action, "annulation sans création", ok ? "bandeau seul, aucun PNG" : "état divergent",
                    ok, "sélection fermée", start, cancelled: true);
                if (!ok) CaptureError("L’annulation n’a pas pu être vérifiée.");
                return;
            }
            stage = "zone sélectionnée";
            var date = DateTime.Now;
            var pixels = ScreenCapture.Read(area.Value);
            stage = "pixels acquis";
            Protect(pixels, date, mode, start);
        }
        catch (Exception ex)
        {
            log.Check(action, "zone valide et PNG protégé", "prise impossible", false, stage, start, cause: ex);
            CaptureError("Zone vide, fenêtre indisponible ou lecture impossible. Vérifie la cible et recommence.");
        }
    }

    void Protect(BitmapSource pixels, DateTime date, int mode, long start)
    {
        while (true)
        {
            WorkingPng png;
            try { png = WorkingPng.Protect(log.WorkPath, pixels); }
            catch (Exception ex)
            {
                log.Check("capture " + Modes[mode], "PNG relu identique", "protection impossible", false,
                    "pixels acquis", start, cause: ex);
                if (!CaptureError("Le PNG n’a pas pu être protégé et vérifié. La prise reste en mémoire. Vérifie le dossier de travail.", true)) return;
                start = Stopwatch.GetTimestamp();
                continue;
            }
            OpenImage(png, date, Modes[mode], start);
            return;
        }
    }

    void OpenImage(WorkingPng png, DateTime date, string name, long start)
    {
        original = png;
        source = name;
        Load(new Sample(0, $"Capture {date:yyyy-MM-dd HH-mm-ss}", date, "", "", "", "", false, 0, []));
        Navigate(true);
        bool shown = Main.IsVisible && !Bar.IsVisible && picture.IsVisible && picture.Source == png.Image &&
            titleField.IsVisible && titleField.Text == draft!.Title && dirty && png.Unchanged(log.WorkPath);
        log.Check("capture " + name, "original protégé dans l’éditeur", shown ? "PNG relu, image affichée" : "écart",
            shown, "PNG décodé", start);
        if (!shown) Notify("Impossible de vérifier l’image dans l’éditeur. Contrôle le PNG provisoire.");
    }

    bool CaptureError(string message, bool retry = false)
    {
        var text = Label(message, 13, "#6d7890");
        text.TextWrapping = TextWrapping.Wrap;
        var actions = Row();
        actions.HorizontalAlignment = Right;
        var panel = Box(Stack(Label("Capture impossible", 15, "#263248", Bold),
            text.Pad(0, 14, 0, 14), actions), White, 16, padding: 23);
        Shadow(panel, 40, 12, .3);
        var alert = Program.Floating(panel, 440, 190, 45, "Ma Capture · Capture impossible");
        bool again = false, abandon = false;
        if (retry)
            actions.Children.Add(ActionButton("Réessayer", () => { again = true; alert.Close(); }, true));
        actions.Children.Add(ActionButton(retry ? "Abandonner la prise" : "Retour au bandeau",
            () => { abandon = true; alert.Close(); }).Pad(7));
        alert.Closing += (_, e) => e.Cancel = retry && !again && !abandon;
        alert.PreviewKeyDown += (_, e) => { if (!retry && e.Key == Key.Escape) alert.Close(); };
        alert.ShowDialog();
        if (!again) ShowBar(Stopwatch.GetTimestamp());
        return again;
    }

    void ConfirmDiscard(Action next, bool recovered = false)
    {
        var png = original!;
        var before = draft;
        Dialog(recovered ? "Capture retrouvée" : "Capture non enregistrée",
            recovered ? "Annuler garde le PNG ouvert. L’archivage est indisponible." :
                "Ne pas enregistrer supprime le PNG et le titre en cours.", null,
            ("Enregistrer", null, true),
            ("Ne pas enregistrer", () =>
            {
                long start = Stopwatch.GetTimestamp();
                try { png.Discard(log.WorkPath); }
                catch (Exception ex)
                {
                    log.Check("abandon", "PNG retiré", "suppression non confirmée", false, "abandon demandé", start, cause: ex);
                    Notify("Abandon impossible. Vérifie le fichier provisoire. L’éditeur reste ouvert.");
                    return;
                }
                original = null;
                Load(null);
                log.Check("abandon", "PNG retiré", "absence vérifiée", true, "PNG supprimé", start);
                next();
            }, false),
            ("Annuler", () =>
            {
                long start = Stopwatch.GetTimestamp();
                bool ok = Main.IsVisible && editing && draft == before && dirty && titleField.Text == before!.Title &&
                    picture.Source == png.Image && png.Unchanged(log.WorkPath);
                log.Check("annulation navigation", "éditeur et PNG intacts", ok ? "travail conservé" : "écart",
                    ok, "dialogue fermé", start, cancelled: true);
                if (!ok) Notify("Le PNG ou le brouillon n’a pas pu être vérifié.");
            }, false));
    }
}
