using MaCapture;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;

static partial class Recette
{
    static readonly string Root = Path.GetFullPath("tests/obj/mc011");
    static string JsonPath(Journal log) => Path.ChangeExtension(log.WorkPath, ".json");
    static string Sql(Journal log, string name, string command)
    {
        using var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(log.DataPath, name + ".db"), Mode = SqliteOpenMode.ReadWrite, Pooling = false
        }.ToString());
        db.Open();
        using var sql = db.CreateCommand();
        sql.CommandText = command;
        return sql.ExecuteScalar()?.ToString();
    }

    // Processus fils arrêté par le parent après confirmation de l'opération réelle.
    static void Produce(Journal log, string stop)
    {
        void At(string point)
        {
            if (point != stop) return;
            Console.WriteLine(point);
            Console.Out.Flush();
            Thread.Sleep(30000);
            throw new Exception("arrêt non reçu");
        }
        var db = new Archive(log.DataPath);
        db.Initialize();
        At("avant");
        var png = WorkingPng.Protect(log.WorkPath, WorkingPng.Open("tests/obj/mc003/prise1.png").Image);
        var work = new WorkFiles(log.WorkPath) { HasPng = true };
        At("png");
        var item = new Sample(0, "Mire", DateTime.Now, "Mires", "Partage, Essai", "", "", false, 0, [])
            { Size = (png.Image.PixelWidth, png.Image.PixelHeight, png.Bytes.Length), Thumbnail = png.Thumbnail([]) };
        work.Write(item, png);
        At("json");
        item = item with { ImageId = db.InsertImage(png.Bytes) };
        At("blob");
        work.Write(item, png);
        At("id");
        item = db.Write(item);
        At("fiche");
        db.Verify(item, png.Bytes);
        At("paire");
        if (stop == "reste")
        {
            png.Discard(log.WorkPath);
            At("reste");
        }
        work.Clear(png);
        At("purge");
        if (stop is "edition" or "maj")
        {
            item = item with { Comment = "Suite" };
            work.Write(item, png);
            At("edition");
            db.Write(item);
            At("maj");
        }
        db.DeleteImage(item);
        At("suppression");
        db.DeleteRecord(item);
        At("fin");
        throw new Exception("point inconnu");
    }

    static void Interrupt(string point, string run)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath)
        {
            UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true,
            ArgumentList = { "--reprise", point, run }
        };
        using var child = Process.Start(info);
        try
        {
            Check(child.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(10)).Result == point
                && !child.HasExited, "frontière confirmée " + point);
        }
        finally
        {
            if (!child.HasExited) child.Kill();
            child.WaitForExit();
        }
    }

    static Workshop Boot(Journal log, bool prompt, int reads, bool proof = false, string failure = null)
    {
        var workshop = new Workshop(false, log);
        Window splash = null;
        if (proof)
        {
            window = splash = MaCapture.Program.Splash(false);
            splash.Show();
            Layout();
        }
        bool alerted = false;
        workshop.Start(Stopwatch.GetTimestamp(), step =>
        {
            if (step < 0)
            {
                Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () =>
                {
                    window = Application.Current.Windows.OfType<Window>().Single(w => w.IsVisible && w.Title.EndsWith("impossible"));
                    alerted = Has("Retour au bandeau");
                    window.Close();
                });
            }
            else if (proof)
            {
                MaCapture.Program.UpdateSplash(splash, step);
                if (step == 2) Proof("G01");
            }
        });
        splash?.Hide();
        window = prompt ? workshop.Main : workshop.Bar;
        Layout();
        Check(alerted == (failure != null) && window.IsVisible && workshop.Main.IsVisible == prompt &&
            workshop.Bar.IsVisible != prompt && (prompt ? Has("Capture retrouvée") : Has("Rectangle")) &&
            workshop.OriginalReads == reads, $"reprise {prompt}, erreur {alerted}, originaux {reads}");
        if (failure != null) Check(log.Read().Contains("\"lastConfirmed\":\"" + failure + "\""), failure);
        if (proof) Proof(prompt ? "G03P" : "G02");
        return workshop;
    }

    static void Stable(Journal log, int count)
    {
        var archive = new Archive(log.DataPath);
        var items = archive.Library();
        archive.CheckIds(items);
        var ids = archive.ImageIds();
        Check(items.Count == count && ids.SetEquals(items.Select(i => i.ImageId.Value)) &&
            !Directory.GetFiles(Path.GetDirectoryName(log.WorkPath)).Any(), $"paires exactes {count}, sans provisoire");
        var second = Boot(log, false, 0);
        second.Bar.Hide();
        Check(ids.SetEquals(archive.ImageIds()) && archive.Library().Count == count, "seconde relance stable");
        foreach (var item in items) archive.OpenRecord(item);
    }

    static void TestRecovery(string[] args)
    {
        var app = MaCapture.Program.Setup();
        string run = args.Length == 3 ? args[2] : DateTime.UtcNow.Ticks.ToString("x");
        if (run.Length > 16 || !run.All(char.IsAsciiHexDigit)) throw new ArgumentException();
        Journal Profile(string name) => new("codex-mc011-" + name, false, Path.Combine(Root, run));
        if (args.Length == 3)
        {
            Produce(Profile(args[1]), args[1]);
            return;
        }
        Directory.CreateDirectory(Output);
        foreach (string point in "avant png json blob id fiche paire reste purge edition maj suppression fin".Split())
        {
            var log = Profile(point);
            Interrupt(point, run);
            Directory.CreateDirectory(Path.GetDirectoryName(log.WorkPath));
            bool prompt = point is "png" or "json" or "blob" or "id" or "edition";
            int reads = point is "avant" or "png" or "json" or "purge" or "suppression" or "fin" ? 0 : 1;
            var w = Boot(log, prompt, reads, point is "avant" or "blob");
            if (prompt)
            {
                if (point is "id" or "blob")
                    Check(new Archive(log.DataPath).ImageIds().SetEquals([1L]), "BLOB protégé avant choix");
                if (point == "edition") Check(Field("Commentaire").Text == "Suite" && !File.Exists(log.WorkPath), "édition seule");
                Click("Enregistrer");
            }
            w.Bar.Hide();
            Stable(log, point is "avant" or "suppression" or "fin" ? 0 : 1);
            if (point is "edition" or "maj") Check(new Archive(log.DataPath).Linked(1).Comment == "Suite", "mise à jour unique");
        }

        Journal Seed(string name, bool interrupted = true)
        {
            var log = Profile(name);
            Directory.CreateDirectory(Path.GetDirectoryName(log.WorkPath));
            var db = new Archive(log.DataPath);
            db.Initialize();
            var png = WorkingPng.Open("tests/obj/mc007/prise1.png");
            foreach (string title in new[] { "Temoin", "Cible" })
            {
                if (!interrupted && title == "Cible") png = WorkingPng.Open("tests/obj/dot-mc007/original2.png");
                var item = db.Write(new Sample(0, title, DateTime.Now, "Mires", "Partage, Essai", "", "", false, 0, [])
                {
                    Size = (png.Image.PixelWidth, png.Image.PixelHeight, png.Bytes.Length),
                    ImageId = db.InsertImage(png.Bytes), Thumbnail = png.Thumbnail([])
                });
                if (interrupted && title == "Cible") db.DeleteImage(item);
            }
            return log;
        }
        var mixed = Seed("mixte");
        Sql(mixed, "images", "INSERT INTO Images SELECT 8,blob,sha256 FROM Images");
        Boot(mixed, false, 0).Bar.Hide();
        Stable(mixed, 1);
        Check(Sql(mixed, "catalogue", "SELECT count(*) FROM CaptureTags WHERE capture_id=1") == "2" &&
            Sql(mixed, "catalogue", "SELECT count(*) FROM Tags") == "2" &&
            Sql(mixed, "catalogue", "SELECT count(*) FROM Categories") == "1" &&
            mixed.Read().Contains("fiches retirées 1, images retirées 1"), "deux orphelins retirés, valeurs communes intactes");

        foreach (string test in new[] { "absent", "verrou", "vide", "ignore", "invalide" })
        {
            var log = Seed(test);
            string file = Path.Combine(log.DataPath, "images.db");
            if (test == "absent") File.Delete(file);
            if (test == "vide") File.WriteAllBytes(file, []);
            if (test == "ignore") Sql(log, "catalogue", "CREATE TRIGGER refus BEFORE DELETE ON Captures BEGIN SELECT RAISE(IGNORE); END");
            if (test == "invalide") File.WriteAllText(JsonPath(log), "{");
            using (var locked = test == "verrou" ? File.Open(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None) : null)
                Boot(log, false, 0, failure: test switch
                {
                    "ignore" => "travail identifié", "invalide" => "contrôle demandé", _ => "identifiants du catalogue vérifiés"
                }).Bar.Hide();
            Check(Sql(log, "catalogue", "SELECT count(*) FROM Captures") == "2" &&
                (test != "absent" || !File.Exists(file)), "aucune fausse purge " + test);
        }

        foreach (string test in new[] { "incoherent", "memecontenu", "autrecontenu", "part", "priorite", "date", "tronque", "pngpart", "identiques", "reutilise", "sansid" })
        {
            var log = Seed(test, false);
            var db = new Archive(log.DataPath);
            var json = JsonPath(log);
            var png = WorkingPng.Open("tests/obj/dot-mc007/original2.png");
            var part = File.ReadAllBytes("tests/obj/dot-mc007/interruption-json.part");
            var state = JsonSerializer.Deserialize<WorkState>(part, Mark.Json);
            Check(part.Length == 405 && state.Sha256 == png.Digest, "témoin Dot");
            if (test is "part" or "priorite" or "date")
            {
                Sql(log, "catalogue", $"UPDATE Captures SET date_capture='{state.DateCapture:O}', titre='Atelier', largeur=460, hauteur=380, octets_png={png.Bytes.Length} WHERE id=2");
                if (test == "priorite")
                    File.WriteAllBytes(json, JsonSerializer.SerializeToUtf8Bytes(state with { Commentaire = "Final" }, Mark.Json));
                if (test == "date") Sql(log, "catalogue", "UPDATE Captures SET date_capture=(SELECT date_capture FROM Captures WHERE id=1) WHERE id=2");
                File.WriteAllBytes(json + ".test.part", part);
                if (test == "date")
                {
                    Boot(log, false, 0, failure: "identifiants des deux bases lus").Bar.Hide();
                    Check(File.Exists(json + ".test.part"), "ID réutilisé, fragment conservé");
                    continue;
                }
                var w = Boot(log, true, 1);
                string expected = test == "part" ? state.Commentaire : "Final";
                Check(Field("Commentaire").Text == expected && !File.Exists(log.WorkPath), "priorité finale ou essai du fragment");
                Click("Enregistrer");
                w.Bar.Hide();
                Stable(log, 2);
                Check(db.Linked(2).Comment == expected && db.Linked(2).Marks.Length == 1, "valeurs appliquées");
                continue;
            }

            if (test is "incoherent" or "memecontenu" or "autrecontenu")
            {
                long orphan = db.InsertImage(File.ReadAllBytes("tests/obj/mc003/prise1.png"));
                if (test == "incoherent")
                    Sql(log, "images", "UPDATE Images SET sha256=(SELECT sha256 FROM Images WHERE id=2) WHERE id=3");
                File.WriteAllBytes(log.WorkPath, png.Bytes);
                var hint = state with { CaptureId = null, ImageId = test == "autrecontenu" ? orphan : 2 };
                File.WriteAllBytes(json, JsonSerializer.SerializeToUtf8Bytes(hint, Mark.Json));
                if (test == "incoherent")
                {
                    Boot(log, false, 1, failure: "identifiants des deux bases lus").Bar.Hide();
                    Check(db.ImageIds().Count == 3 && File.Exists(json), "SHA trompeur, aucune purge");
                    continue;
                }
                long good = db.InsertImage(png.Bytes);
                var appWindow = Boot(log, true, test == "autrecontenu" ? 2 : 1);
                Check(db.ImageIds().SetEquals([1L, 2L, good]), "seul le bon orphelin subsiste");
                Click("Enregistrer");
                appWindow.Bar.Hide();
                Stable(log, 3);
                Check(db.Linked(2).Title == "Cible" && db.Linked(good).Title == "Atelier", "SHA déjà archivé indépendant");
                continue;
            }

            var bytes = File.ReadAllBytes("tests/obj/mc003/prise1.png");
            File.WriteAllBytes(log.WorkPath + (test == "pngpart" ? ".test.part" : ""), bytes);
            if (test == "tronque") File.WriteAllText(json, "{");
            if (test is "identiques" or "reutilise" or "sansid")
            {
                db.InsertImage(bytes);
                db.InsertImage(bytes);
                var draft = state with { CaptureId = null, ImageId = test == "identiques" ? 4 : test == "reutilise" ? 2 : null,
                    Sha256 = WorkingPng.Decode(bytes).Digest };
                File.WriteAllBytes(json, JsonSerializer.SerializeToUtf8Bytes(draft, Mark.Json));
            }
            bool match = test is "identiques" or "reutilise" or "sansid";
            var workshop = Boot(log, true, match ? 1 : 0);
            long target = test == "identiques" ? 4 : 3;
            if (match) Check(db.ImageIds().SetEquals([1L, 2L, target]) &&
                log.Read().Contains($"lectures SHA seuls {(test == "identiques" ? 0 : 1)}"), "priorité ID et SHA limités");
            Click("Enregistrer");
            workshop.Bar.Hide();
            Stable(log, 3);
            Check(db.Original(target).SequenceEqual(bytes) && db.Linked(2).Title == "Cible", "aucun rattachement abusif");
        }
        app.Shutdown();
    }
}
