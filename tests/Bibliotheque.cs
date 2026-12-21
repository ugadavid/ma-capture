using MaCapture;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static partial class Recette
{
    static void TestLibrary()
    {
        var log = new Journal("longue-mc008", false, Output);
        Directory.CreateDirectory(log.DataPath);
        foreach (var name in new[] { "catalogue.db", "images.db" })
            File.Delete(Path.Combine(log.DataPath, name));
        var db = new Archive(log.DataPath);
        db.Initialize();
        var bitmap = BitmapSource.Create(40, 30, 96, 96, PixelFormats.Bgr24, null, new byte[3600], 120);
        var png = WorkingPng.Protect(log.WorkPath, bitmap);
        png.Discard(log.WorkPath);
        var thumb = png.Thumbnail([]);
        var date = new DateTime(2026, 12, 21, 12, 0, 0);
        for (int i = 1; i <= 64; i++)
        {
            var title = i == 64 ? new string('W', 220) : "Doublon";
            db.Write(new Sample(0, title, date.AddMinutes(i % 17), "Tests", "Essai", $"Fiche {i}", "", false, 0, [])
            {
                Thumbnail = thumb, ImageId = db.InsertImage(png.Bytes), Size = (40, 30, png.Bytes.Length)
            });
        }
        using (var sql = new SqliteConnection($"Data Source={Path.Combine(log.DataPath, "catalogue.db")};Pooling=False"))
        {
            sql.Open();
            using var cmd = sql.CreateCommand();
            cmd.CommandText = "UPDATE Captures SET miniature=NULL WHERE id=50";
            cmd.ExecuteNonQuery();
        }
        var workshop = new Workshop(false, log);
        workshop.ShowBar(Stopwatch.GetTimestamp());
        window = workshop.Bar;
        Layout();
        Click("Bibliothèque");
        window = workshop.Main;
        Layout();
        int[] expected = Enumerable.Range(1, 64).OrderByDescending(i => i % 17).ThenByDescending(i => i).ToArray();
        Border[] Boxes() => All<Border>().Where(b => AutomationProperties.GetAutomationId(b).StartsWith("capture-")).ToArray();
        bool Same() => Boxes().Select(AutomationProperties.GetAutomationId).SequenceEqual(expected.Select(id => $"capture-{id}"))
            && Boxes().All(b => Find<TextBlock>(b).Any(t => t.Text == (AutomationProperties.GetAutomationId(b) == "capture-64" ? new string('W', 220) : "Doublon")));
        ScrollViewer View() => All<ScrollViewer>().Single(v => v.ScrollableHeight > 500);
        void OpenAt(int index)
        {
            Find<Button>(Boxes()[index]).First(b => Name(b).StartsWith("Ouvrir ")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Layout();
            Check(Field("Description").Text == $"Fiche {expected[index]}", $"ouverture ID {expected[index]}");
        }
        Check(Same() && Field("Recherche").IsEnabled && !All<CheckBox>().Any(), "64 cartes par date puis ID, titres, recherche active, aucune case");
        Field("Recherche").Text = "Fiche 63";
        Layout();
        Check(Boxes().Select(AutomationProperties.GetAutomationId).SequenceEqual(["capture-63"]), "description seule");
        Click("Tests");
        Click("Liste");
        Check(Boxes().Length == 1 && Field("Recherche").Text == "Fiche 63" && workshop.OriginalReads == 0, "filtre et recherche sans original");
        Click("Mosaïque");
        Click("Réinitialiser");
        Check(Same() && Field("Recherche").IsKeyboardFocused, "retour aux 64 fiches et à la saisie");
        Check(!Find<Image>(Boxes()[0]).Any() && All<Image>().Count() == 63, "aperçu absent isolé");
        Proof("longue");
        View().ScrollToVerticalOffset(760);
        Layout();
        double y = View().VerticalOffset;
        workshop.BlockNextRender = true;
        Click("Liste");
        Check(Same() && View().VerticalOffset == y && Has("Changement de vue impossible. La vue précédente est conservée."),
            $"panne silencieuse sur disque, ancre {y}");
        Proof("panne-reelle");
        Click("Liste");
        Check(Same() && Has("40 × 30") && !Has("Changement de vue impossible. La vue précédente est conservée."), "réessai, mêmes 64 lignes et dimensions");
        window.Width = 740;
        window.Height = 540;
        Layout();
        View().ScrollToVerticalOffset(1800);
        View().ScrollToHorizontalOffset(85);
        Layout();
        Proof("liste-etroite");
        Click("Réduire");
        Check(window.WindowState == WindowState.Minimized, "liste réduite");
        window.WindowState = WindowState.Normal;
        Layout();
        Check(View().VerticalOffset == 1800 && View().HorizontalOffset == 85, "défilement après réduction");
        Check(View().ExtentWidth == 862, $"largeur de table bornée à {View().ExtentWidth} malgré le titre long");
        Check(workshop.OriginalReads == 0 && Same(), "0 BLOB du démarrage à la liste défilée");
        OpenAt(32);
        Click("Bibliothèque");
        Check(Same() && View().VerticalOffset == 1800 && View().HorizontalOffset == 85, $"retour liste {View().VerticalOffset} / {View().HorizontalOffset}");
        Click("Mosaïque");
        Check(Same() && Boxes()[32].TranslatePoint(new(), View()).Y is >= 0 and < 240, "même fiche à la bascule");
        y = View().VerticalOffset;
        OpenAt(32);
        Click("Bibliothèque");
        Check(Same() && View().VerticalOffset == y, $"retour mosaïque {View().VerticalOffset} / {y}");
        Proof("mosaique-etroite");
        window.Width = 1198;
        window.Height = 730;
        Layout();
        Check(workshop.OriginalReads == 2 && Same(), "2 BLOB pour 2 ouvertures, redimensionnement");
        OpenAt(0);
        Field("Description").Text = "Aperçu réparé";
        Click("Enregistrer");
        Click("Bibliothèque");
        Check(db.Linked(50)?.Thumbnail != null && All<Image>().Count() == 64, "aperçu régénéré après édition");
        int reads = workshop.OriginalReads;
        window.Width = 740;
        window.Height = 540;
        Layout();
        Click("Tests");
        Field("Recherche").Text = "Fiche 63";
        Layout();
        Click("Ajouter aux favoris");
        Check(Boxes().Length == 1 && db.Linked(63)?.Favorite == true && Has("Réinitialiser"), "favori filtré en format réduit");
        Proof("filtre-etroit");
        Click("Favoris");
        Click("Liste");
        var star = All<Button>().Single(b => Name(b) == "Retirer des favoris");
        star.BringIntoView();
        Layout();
        Proof("favoris-etroit");
        Click("Retirer des favoris");
        Check(!Boxes().Any() && db.Linked(63)?.Favorite == false && workshop.OriginalReads == reads,
            "dernier favori retiré, résultat vide sans lecture d’original");
        Click("Réinitialiser");
        Check(Same(), "retour aux 64 lignes après retrait");
        window.Hide();
    }
}
