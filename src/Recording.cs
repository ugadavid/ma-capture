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
            if (work.HasPng && !work.Intact(png)) throw new InvalidDataException();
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
}
