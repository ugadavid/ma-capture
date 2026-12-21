using Microsoft.Win32;
using System.IO;

namespace MaCapture;

sealed partial class Workshop
{
    void ChooseZip(bool restore)
    {
        long start = Stopwatch.GetTimestamp();
        string action = restore ? "restauration ZIP" : "sauvegarde ZIP";
        string stage = "commande reçue";
        bool changed = dirty;

        void Stop(bool cancelled)
        {
            log.Check(action, "aucun transfert", cancelled ? "interruption respectée" : "travail non résolu",
                cancelled, stage, start, cancelled: cancelled);
        }

        void Fail(Exception ex)
        {
            log.Check(action, "deux bases vérifiées", "opération non confirmée", false, stage, start, cause: ex);
            if (archive.RestorePending)
            {
                initialized = false;
                CaptureError("Restauration interrompue. Libère l’accès aux bases puis ouvre la bibliothèque pour terminer le contrôle.");
                return;
            }
            Notify(restore ? "Restauration impossible. Vérifie le ZIP de Ma Capture et l’accès aux bases."
                : "Sauvegarde impossible. Vérifie les bases et l’emplacement du ZIP.");
        }

        void Replace(string path)
        {
            try
            {
                stage = "remplacement confirmé";
                archive.Restore(path);
                stage = "paire remplacée et vérifiée";
                initialized = false;
                Load(null);
                original = null;
                source = filter = search = tag = "";
                sort = "Date (récent)";
                viewport = null;
                anchorId = 0;
                scrollX = scrollY = 0;
                editing = false;
                if (Resume(start))
                {
                    log.Check(action, "bibliothèque disponible", "contrôle à reprendre", false, stage, start);
                    return;
                }
                FitHeight(list && records.Count == 10 ? 861 : 730);
                Render();
                if (!Displayed(list, Matches())) throw new InvalidDataException();
                log.Check(action, "bibliothèque du ZIP", "paire relue et bibliothèque affichée", true, stage, start);
                Notify("Bibliothèque restaurée.");
            }
            catch (Exception ex) { Fail(ex); }
            finally { restoreEnded = Environment.TickCount; }
        }

        void SelectFile()
        {
            try
            {
                if (changed) Render(); // Afficher aussi l'abandon si le sélecteur est ensuite annulé.
                toast.Visibility = Visibility.Collapsed;
                stage = "travail résolu";
                FileDialog dialog = restore ? new OpenFileDialog { Title = "Restaurer la bibliothèque" } :
                    new SaveFileDialog
                    {
                        Title = "Sauvegarder la bibliothèque", FileName = $"Ma Capture {DateTime.Now:yyyy-MM-dd HH-mm-ss}.zip",
                        OverwritePrompt = true, CreateTestFile = false
                    };
                dialog.Filter = "Bibliothèque Ma Capture (*.zip)|*.zip";
                dialog.DefaultExt = ".zip";
                dialog.RestoreDirectory = true;
                dialog.AddToRecent = false;
                var current = draft;
                void Cancel()
                {
                    bool ok = current == draft && !dirty && Main.IsVisible &&
                        (editing ? draft == null || FieldsMatch(draft) : Displayed(list, Matches()));
                    Stop(ok);
                    Notify(!ok ? "État de la bibliothèque non confirmé." :
                        restore ? "Restauration annulée." : "Sauvegarde annulée.");
                }
                if (dialog.ShowDialog(Main) != true) { Cancel(); return; }
                if (current != draft || dirty) throw new InvalidOperationException();
                stage = "fichier choisi";
                if (restore)
                {
                    Dialog("Remplacer la bibliothèque actuelle ?",
                        "Le ZIP remplacera toutes tes captures et leurs fiches. Les changements apportés depuis cette sauvegarde seront perdus.",
                        null, ("Annuler", Cancel, false), ("Remplacer", () => Replace(dialog.FileName), true));
                    return;
                }
                archive.Backup(dialog.FileName);
                log.Check(action, "ZIP exploitable", "deux bases extraites et vérifiées, ZIP final identique",
                    true, "archive relue", start);
                Notify("Sauvegarde ZIP vérifiée.");
            }
            catch (Exception ex) { Fail(ex); }
        }
        Leave(SelectFile, Stop);
    }
}
