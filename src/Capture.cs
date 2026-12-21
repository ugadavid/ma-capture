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

    internal void Start(long start, Action<int>? progress = null)
    {
        if (demo || !Resume(start, progress)) ShowBar(start);
    }

    void Capture(int mode)
    {
        long start = Stopwatch.GetTimestamp();
        if (Resume(start)) return;
        string action = "capture " + Modes[mode];
        Bar.Hide();
        string stage = "sélection demandée";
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
            stage = "sélection terminée, validation de cible";
            var date = DateTime.Now;
            var pixels = ScreenCapture.Read(area.Value, () => stage = "cible validée, lecture des pixels");
            stage = "pixels lus, protection du PNG";
            Protect(pixels, date, mode, start);
        }
        catch (Exception ex)
        {
            string reason = ex is ScreenCapture.CaptureFailure ? ex.Message : "Échec de la prise.";
            log.Check(action, "zone valide et PNG protégé", reason, false, stage, start, cause: ex);
            CaptureError(reason + " Vérifie la cible et recommence.");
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
            work.HasPng = true;
            OpenImage(png, NewRecord(date), Modes[mode], start, fresh: true);
            return;
        }
    }

    static Sample NewRecord(DateTime date) =>
        new(0, Sample.DefaultTitle(date), date, "", "", "", "", false, 0, []);

    void OpenImage(WorkingPng png, Sample item, string name, long start, bool fresh = false)
    {
        original = png;
        source = name;
        Load(item);
        dirty = true;
        Navigate(true);
        if (fresh) ProtectDraft();
        bool shown = MainShown && !Bar.IsVisible && picture.IsVisible && ImageShown() &&
            titleField.IsVisible && titleField.Text == draft!.Title && dirty && work.Intact(png);
        log.Check("capture " + name, "original protégé dans l’éditeur", shown ? "PNG relu, image affichée" : "écart",
            shown, fresh ? "sélection et cible validées, pixels lus, PNG protégé et décodé" : "PNG décodé", start);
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

    void ConfirmDiscard(Action next, bool recovered = false, Action? resumeInput = null, Action<bool>? interrupted = null)
    {
        var png = original!;
        var before = draft!;
        var context = (zoom, fitImage, selected, tool, info);
        if (protectTimer.IsEnabled) ProtectDraft();
        Dialog(recovered ? "Capture retrouvée" : "Modifications non enregistrées",
            cleanupPending ? "La capture est enregistrée. Réessaie le nettoyage avant de poursuivre." :
            recovered && work.Tentative ? "Écriture interrompue. Vérifie le travail retrouvé avant de l’enregistrer." :
            "Souhaites-tu enregistrer la capture avant de poursuivre ?", null,
            ("Enregistrer", () =>
            {
                if (Save()) next();
                else { interrupted?.Invoke(false); resumeInput?.Invoke(); }
            }, true),
            ("Ne pas enregistrer", () =>
            {
                long start = Stopwatch.GetTimestamp();
                try
                {
                    if (!demo && before.Id != 0)
                    {
                        var saved = records.Single(x => x.Id == before.Id);
                        archive.Verify(saved, png.Bytes);
                    }
                    if (!demo) work.Clear(png);
                }
                catch (Exception ex)
                {
                    log.Check("abandon", "provisoire retiré", "suppression non confirmée", false, "abandon demandé", start, cause: ex);
                    Notify("Abandon impossible. Vérifie le dossier de travail. L’éditeur reste ouvert.");
                    interrupted?.Invoke(false);
                    resumeInput?.Invoke();
                    return;
                }
                var restored = records.Find(x => x.Id == before.Id);
                Load(restored);
                original = restored == null ? null : png;
                source = restored == null ? "" : "Bibliothèque";
                log.Check("abandon", "provisoire retiré", "absence vérifiée", true, "nettoyage vérifié", start);
                next();
            }, false),
            ("Annuler", () =>
            {
                long start = Stopwatch.GetTimestamp();
                bool ok = Main.IsVisible && editing && draft == before && dirty && FieldsMatch(before) &&
                    (zoom, fitImage, selected, tool, info) == context && status.Text == State && ImageShown() &&
                    (demo || (cleanupPending ? work.Intact(png) : work.Matches(before, png)));
                log.Check("annulation navigation", "éditeur et travail intacts", ok ? "travail conservé" : "écart",
                    ok, "dialogue fermé", start, cancelled: true);
                if (!ok) Notify("L’image ou le brouillon n’a pas pu être vérifié.");
                interrupted?.Invoke(ok);
                resumeInput?.Invoke();
            }, false));
    }
}
