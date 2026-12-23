using MaCapture;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static partial class Recette
{
    static void TestZip(string[] args)
    {
        var app = MaCapture.Program.Setup();
        string run = args.Length == 2 ? args[1] : DateTime.UtcNow.Ticks.ToString("x");
        if (run.Length > 16 || !run.All(char.IsAsciiHexDigit)) throw new ArgumentException();
        string folder = Path.GetFullPath("tests/obj/mc012/" + run);
        var a = new Journal("codex-mc012-A", false, folder);
        var b = new Journal("codex-mc012-B", false, folder);
        var first = new Archive(a.DataPath);
        var second = new Archive(b.DataPath);
        string zip = Path.Combine(folder, "A.zip");
        if (args.Length == 2)
        {
            second.Restore(zip, () =>
            {
                Console.WriteLine("catalogue-ok");
                Console.Out.Flush();
                Thread.Sleep(30000);
                throw new TimeoutException();
            });
            return;
        }

        static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        string B(string file) => Path.Combine(b.DataPath, file + ".db");
        string PairB() => Hash(B("catalogue")) + Hash(B("images"));
        static void Refused(Action run, string label)
        {
            try { run(); }
            catch (Exception ex) { Check(true, label + " refusé " + ex.GetType().Name); return; }
            throw new Exception(label + " accepté");
        }
        void Add(Archive db, string name, byte color)
        {
            var pixels = BitmapSource.Create(120, 80, 96, 96, PixelFormats.Bgr24, null,
                Enumerable.Repeat(color, 120 * 80 * 3).ToArray(), 360);
            var png = WorkingPng.Protect(Path.Combine(folder, name + ".png"), pixels);
            var item = new Sample(0, name, DateTime.Now, "Mires", "Un, Deux", "Essai", "Texte", false, 0,
                [new("Rectangle", new(4, 6), new(44, 34), "#e34a65", 20)]);
            db.Write(item with { Size = (120, 80, png.Bytes.Length), Thumbnail = png.Thumbnail(item.Marks),
                ImageId = db.InsertImage(png.Bytes) });
        }

        first.Initialize();
        second.Initialize();
        Add(second, "B", 50);
        Add(second, "B2", 150);
        using (var cat = new SqliteConnection($"Data Source={a.DataPath}/catalogue.db;Pooling=False"))
        using (var img = new SqliteConnection($"Data Source={a.DataPath}/images.db;Pooling=False"))
        {
            cat.Open();
            img.Open();
            foreach (var connection in new[] { cat, img })
            {
                using var enable = connection.CreateCommand();
                enable.CommandText = "PRAGMA journal_mode=WAL";
                Check(enable.ExecuteScalar() is "wal", "mode WAL");
                enable.CommandText = "SELECT count(*) FROM sqlite_schema";
                enable.ExecuteScalar();
            }
            Add(first, "A", 230);
            first.Favorite(first.Library().Single(), true);
            Check(Directory.GetFiles(a.DataPath, "*.db-wal").All(p => new FileInfo(p).Length > 32)
                && Directory.GetFiles(a.DataPath, "*.db-wal").Length == 2, "deux WAL non vides");
            first.Backup(zip);
        }
        string saved = Hash(zip);
        Refused(() => second.Backup(zip, p => File.WriteAllText(p, "incomplet")), "contrôle avant publication");
        using (File.OpenRead(zip)) Refused(() => second.Backup(zip), "ZIP verrouillé");
        using (File.Open(B("images"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Refused(() => second.Backup(zip), "copie images");
        Check(Hash(zip) == saved, "ancien ZIP intact");
        string before = PairB();
        string unpacked = Path.Combine(folder, "copies");
        ZipFile.ExtractToDirectory(zip, unpacked);
        Check(new Archive(unpacked).Library().Single().Favorite, "favori WAL inclus");
        string bad = zip + ".bad";
        void Reject(string label)
        {
            Refused(() => second.Restore(bad), label);
            Check(PairB() == before, "B intact");
        }
        void Pack(params string[] names)
        {
            using var stream = File.Create(bad);
            using var z = new ZipArchive(stream, ZipArchiveMode.Create);
            z.Comment = Hash(Path.Combine(unpacked, "catalogue.db")) + Hash(Path.Combine(unpacked, "images.db"));
            foreach (string name in names) z.CreateEntryFromFile(Path.Combine(unpacked, Path.GetFileName(name)), name);
        }
        Pack("catalogue.db"); Reject("incomplet");
        Pack("catalogue.db", "catalogue.db"); Reject("doublon");
        Pack("catalogue.db", "../images.db"); Reject("traversée");
        Pack("catalogue.db", "images.db", "Images.db"); Reject("supplément");
        var raw = File.ReadAllBytes(zip);
        File.WriteAllBytes(bad, raw[..^40]); Reject("tronqué");
        raw[30] = (byte)'/'; File.WriteAllBytes(bad, raw); Reject("nom local divergent");
        raw = File.ReadAllBytes(zip);
        raw[62] ^= 0x40; File.WriteAllBytes(bad, raw); Reject("flux corrompu");
        raw = File.ReadAllBytes(zip);
        raw[14] ^= 1;
        int central = BitConverter.ToInt32(raw, raw.Length - 128 - 6);
        raw[central + 16] ^= 1;
        File.WriteAllBytes(bad, raw); Reject("CRC divergent");
        foreach (var (name, sql) in new (string, string)[] {
            ("catalogue", "ALTER TABLE Tags ADD COLUMN extra TEXT"),
            ("catalogue", "CREATE TRIGGER intrus AFTER DELETE ON Tags BEGIN SELECT 1; END"),
            ("catalogue", "PRAGMA foreign_keys=OFF; DELETE FROM Tags"),
            ("catalogue", "UPDATE Captures SET annotations_json='{}'"),
            ("catalogue", "UPDATE Captures SET miniature=x'01'"),
            ("catalogue", "UPDATE Captures SET largeur=10"),
            ("images", "DELETE FROM Images"),
            ("images", "UPDATE Images SET sha256=zeroblob(32)"),
            ("images", "INSERT INTO Images(blob,sha256) SELECT blob,sha256 FROM Images") })
        {
            ZipFile.ExtractToDirectory(zip, unpacked, true);
            using (var db = new SqliteConnection($"Data Source={unpacked}/{name}.db;Pooling=False"))
            {
                db.Open();
                using var cmd = db.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            Pack("catalogue.db", "images.db");
            Reject(sql);
        }
        FileStream locked = null;
        try
        {
            Refused(() => second.Restore(zip, () => locked = File.OpenRead(B("images"))), "seconde substitution");
            Check(locked != null && PairB() == before, "B intégralement rétabli sous verrou");
        }
        finally { locked?.Dispose(); }

        using (var child = Process.Start(new ProcessStartInfo(Environment.ProcessPath)
        {
            UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true,
            ArgumentList = { "--zip", run }
        }))
        {
            try
            {
                Check(child.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(15)).Result == "catalogue-ok"
                    && second.Library().Single().Title == "A" && second.ImageIds().Count == 2, "état mixte A/B constaté");
            }
            finally
            {
                if (!child.HasExited) child.Kill();
                child.WaitForExit();
            }
        }
        Check(second.Library().Single().Title == "A" && second.ImageIds().Count == 2, "arrêt réel entre substitutions");
        using (File.OpenRead(B("catalogue")))
            Refused(() => second.RecoverRestore(), "retour verrouillé, marqueur conservé");
        Boot(b, false, 0).Bar.Hide();
        Check(before == PairB() && second.Library().Count == 2 && !Directory.Exists(Path.Combine(b.DataPath, "restauration")),
            "B 2/2 identique après reprise avant purge");
        second.Restore(zip);
        Boot(b, false, 0).Bar.Hide();
        var result = second.Library().Single();
        Check(result.Title == "A" && result.Favorite && result.Marks.Single().Width == 20 && result.Tags == "Un, Deux"
            && second.OpenRecord(result).SequenceEqual(first.Original(1)), "B → A après relance, 20 px et original intact");
        second.ValidatePair();
        app.Shutdown();
    }
}
