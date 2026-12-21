using System.IO;

namespace MaCapture;

sealed partial class Workshop
{
    bool cleanupPending, initialized;

    bool LoadRecord(Sample item)
    {
        if (!demo)
        {
            long start = Stopwatch.GetTimestamp();
            try
            {
                var png = WorkingPng.Decode(archive.OpenRecord(item));
                original = png;
                source = "Bibliothèque";
            }
            catch (Exception ex)
            {
                log.Check("ouverture", "paire lisible", "lecture impossible", false, "fiche choisie", start, cause: ex);
                Notify("Impossible de vérifier cette fiche et son image.");
                return false;
            }
        }
        Load(item);
        return true;
    }

    void ProtectDraft()
    {
        protectTimer.Stop();
        if (demo || !dirty || draft == null || cleanupPending) return;
        long start = Stopwatch.GetTimestamp();
        try
        {
            work.Write(draft, original!);
            log.Check("provisoire", "JSON à jour", "JSON relu", true, "remplacement vérifié", start);
        }
        catch (Exception ex)
        {
            log.Check("provisoire", "JSON à jour", "écriture non confirmée", false, "saisie en mémoire", start, cause: ex);
            Notify("Protection du brouillon indisponible. Garde l’éditeur ouvert et réessaie Enregistrer.");
        }
    }

    void Remember(Sample item)
    {
        int index = records.FindIndex(x => x.Id == item.Id);
        if (index < 0) records.Insert(0, item);
        else records[index] = item;
    }

    bool SaveArchive()
    {
        protectTimer.Stop();
        long start = Stopwatch.GetTimestamp();
        var png = original!;
        string stage = "éditeur ouvert";
        string message = "Provisoire indisponible. Vérifie le dossier de travail et réessaie.";
        try
        {
            if (work.HasPng && !png.Unchanged(log.WorkPath)) throw new InvalidDataException();
            if (dirty && !cleanupPending)
            {
                draft = draft!.ForStorage();
                ShowStoredFields();
                work.Write(draft, png);
                stage = "JSON relu";
                message = "Image non vérifiée. Le travail reste ouvert.";
                if (draft!.ImageId == null)
                {
                    if (!work.HasPng) throw new InvalidDataException();
                    draft = draft with { ImageId = archive.InsertImage(png.Bytes) };
                }
                long imageId = draft.ImageId.Value;
                archive.CheckImage(imageId, png.Bytes);
                stage = "image et empreinte relues";
                message = "Image vérifiée. Écriture de la fiche non confirmée. Réessaie Enregistrer.";
                if (draft.Id == 0)
                {
                    work.Write(draft, png);
                    // Un commit peut avoir réussi sans que l'appelant en ait reçu confirmation.
                    if (archive.Linked(imageId) is Sample stored)
                    {
                        if (stored.Date != draft.Date) throw new InvalidDataException();
                        draft = draft with { Id = stored.Id };
                    }
                }
                var item = draft with { Size = (png.Image.PixelWidth, png.Image.PixelHeight, png.Bytes.Length) };
                var saved = records.Find(x => x.Id == item.Id);
                if (saved?.Preview == null || !saved.Marks.SequenceEqual(item.Marks))
                {
                    var thumbnail = png.Thumbnail(item.Marks);
                    item = item with { Thumbnail = thumbnail, Preview = WorkingPng.Decode(thumbnail).Image };
                }
                draft = archive.Write(item);
                stage = "transaction catalogue validée";
            }

            message = "Paire non vérifiée. Le travail reste ouvert.";
            archive.Verify(draft!, png.Bytes);
            stage = "fiche, liens, miniature et original vérifiés";
            Remember(draft!);
            if (dirty)
            {
                cleanupPending = true;
                status.Text = State;
                message = "Capture enregistrée. Nettoyage impossible. Réessaie Enregistrer.";
                work.Clear(png);
            }
            dirty = cleanupPending = false;
            status.Text = State;
            log.Check("enregistrement", "paire exacte sans provisoire", "fiche et liens relus, original vérifié, travail terminé",
                true, "paire vérifiée", start);
            Notify("Capture enregistrée dans la bibliothèque.");
            return true;
        }
        catch (Exception ex)
        {
            log.Check("enregistrement", "paire exacte sans provisoire", message, false, stage, start, cause: ex);
            Notify(message);
            return false;
        }
    }

    bool Resume(long start)
    {
        try
        {
            var state = work.Inspect();
            var png = WorkingPng.Open(log.WorkPath);
            work.HasPng = png != null;
            if (!initialized)
            {
                archive.Initialize();
                var saved = archive.Library();
                records.Clear();
                records.AddRange(saved);
                initialized = true;
            }
            if (state == null && png == null) return false;

            var linked = state?.ImageId is long imageId ? records.SingleOrDefault(x => x.ImageId == imageId) : null;
            if (state?.CaptureId != null && linked?.Id != state.CaptureId) throw new InvalidDataException();
            if (linked != null)
            {
                if (linked.Date != state!.DateCapture) throw new InvalidDataException();
                png ??= WorkingPng.Decode(archive.Original(linked.ImageId!.Value));
                archive.Verify(linked.Preview == null ? linked : linked with { Thumbnail = png.Thumbnail(linked.Marks) }, png.Bytes);
            }
            if (png == null || (state != null && state.Sha256 != png.Digest))
                throw new InvalidDataException();
            // Un premier enregistrement interrompu peut encore porter un capture_id nul.
            if (linked != null && (WorkState.From(linked, png) with { CaptureId = state!.CaptureId }).Same(state))
            {
                work.Clear(png);
                log.Check("reprise", "paire exacte sans provisoire", "reliquat retiré", true, "paire vérifiée", start);
                return false;
            }

            var date = state?.DateCapture ?? File.GetLastWriteTime(log.WorkPath);
            var item = linked ?? NewRecord(date) with { ImageId = state?.ImageId };
            if (state != null) item = state.ApplyTo(item);
            OpenImage(png, item, "Travail retrouvé", start);
            ConfirmDiscard(() => ShowBar(Stopwatch.GetTimestamp()), true);
        }
        catch (Exception ex)
        {
            log.Check("reprise", "bases et travail lisibles", "contrôle impossible", false, "contrôle demandé", start, cause: ex);
            CaptureError("Vérification des bases ou du travail en cours impossible. Vérifie leur accès avant de réessayer.");
        }
        return true;
    }
}
