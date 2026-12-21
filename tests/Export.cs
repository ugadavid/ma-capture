using MaCapture;
using System.Diagnostics;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static partial class Recette
{
    static void TestExport()
    {
        Check(ImageExport.Name("Éclair : idée ?") == "Éclair idée" && ImageExport.Name(" ...") == "Capture"
            && ImageExport.Name("con.txt") == "_con.txt" && ImageExport.Name("Lpt³ .") == "_Lpt³"
            && ImageExport.Name(new string('x', 119) + "🙂").Length == 119, "noms Windows et accents");
        var log = new Journal("codex-mc010", false, Output);
        var db = new Archive(log.DataPath);
        db.Initialize();
        var bitmap = BitmapSource.Create(41, 31, 96, 96, PixelFormats.Bgr24, null, new byte[41*31*3], 123);
        var png = WorkingPng.Protect(log.WorkPath, bitmap);
        png.Discard(log.WorkPath);
        if (db.Linked(1) == null)
            db.Write(new Sample(0, "Test export", DateTime.Now, "", "", "", "", false, 0,
                [new Mark("Ligne", new(2, 4), new(35, 4), "#e34a65", 4)])
                { Thumbnail = png.Thumbnail([]), ImageId = db.InsertImage(png.Bytes), Size = (41, 31, png.Bytes.Length) });
        var workshop = new Workshop(false, log);
        workshop.ShowBar(Stopwatch.GetTimestamp());
        window = workshop.Bar;
        Layout();
        Click("Bibliothèque");
        window = workshop.Main;
        Layout();
        Click("Ouvrir Test export");
        var path = Path.Combine(Output, "codex-mc010.png");
        File.WriteAllText(path, "ancien");
        void Failure(string target, Action<string> inject = null)
        {
            workshop.ExportFile(target, false, Stopwatch.GetTimestamp(), inject);
            Layout();
            Check(Has("Export non confirmé. Vérifie le format et l’accès au fichier.") && Has("Capture enregistrée")
                && log.Read().Split(Environment.NewLine)[0].Contains("\"result\":\"error\""), "échec signalé et journalisé");
        }
        try
        {
            Failure(Path.Combine(Output, "dossier-absent", "a.png"));
            using (File.OpenRead(path)) Failure(path);
            Check(File.ReadAllText(path) == "ancien", "ancien fichier intact après verrou");
            Failure(path, target => File.WriteAllBytes(target, png.Bytes));
            Check(File.ReadAllText(path) == "ancien" && log.Read().Split(Environment.NewLine)[0].Contains("InvalidDataException"),
                "faux succès, PNG valide sans ligne, mêmes dimensions, précédent rétabli");
            Failure(path, target => Save("codex-mc010", new CroppedBitmap(bitmap, new(0, 0, 40, 31))));
            Check(File.ReadAllText(path) == "ancien", "dimensions fausses");
            workshop.ExportFile(path, false, Stopwatch.GetTimestamp());
            Layout();
            Check(Has("Image PNG exportée.") && Has("Capture enregistrée"), "remplacement et état propre");
            try { ImageExport.Verify(path, bitmap, true); throw new Exception("format"); }
            catch (InvalidDataException) { Check(true, "PNG au lieu de JPEG détecté"); }
        }
        finally { File.Delete(path); }
        window.Hide();
    }
}
