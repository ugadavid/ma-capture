using System.IO;

namespace MaCapture;

sealed partial class Archive
{
    string Staging => Path.Combine(directory, "restauration");
    string Marker => Path.Combine(Staging, "retour");
    Archive Previous => new(Path.Combine(Staging, "avant"));
    internal bool RestorePending { get; private set; }

    static bool Exists(string path)
    {
        try { File.GetAttributes(path); return true; }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }

    void WithoutJournals()
    {
        foreach (string name in Bases)
            foreach (string suffix in new[] { "-wal", "-shm", "-journal" })
                Check(!Exists(FileOf(name) + suffix));
    }

    void ClearStaging()
    {
        if (!Exists(Staging)) return;
        Check(!File.GetAttributes(Staging).HasFlag(FileAttributes.ReparsePoint));
        foreach (string folder in new[] { "avant", "apres" })
        {
            string path = Path.Combine(Staging, folder);
            if (!Exists(path)) continue;
            Check(!File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint));
            foreach (string name in Bases)
                foreach (string suffix in new[] { "", "-wal", "-shm", "-journal", ".part" })
                    File.Delete(Path.Combine(path, name + ".db" + suffix));
            Directory.Delete(path);
        }
        File.Delete(Marker + ".part");
        Directory.Delete(Staging);
    }

    // Le marqueur reste présent jusqu'à vérification complète du retour.
    // Les copies ne sont jamais consommées, même si ce retour est lui-même interrompu.
    internal bool RecoverRestore()
    {
        if (!Exists(Staging)) return false;
        Check(!File.GetAttributes(Staging).HasFlag(FileAttributes.ReparsePoint));
        bool interrupted = Exists(Marker);
        if (interrupted)
        {
            var old = Previous;
            Check(!File.GetAttributes(Path.Combine(Staging, "avant")).HasFlag(FileAttributes.ReparsePoint));
            string expected = File.ReadAllText(Marker);
            Check(old.Pair() == expected);
            WithoutJournals();
            foreach (string name in Bases)
            {
                string source = old.FileOf(name), target = FileOf(name);
                if (Exists(target) && Digest(target) == Digest(source)) continue;
                File.Delete(source + ".part");
                File.Copy(source, source + ".part");
                File.Move(source + ".part", target, true);
            }
            Check(Pair() == expected);
            File.Delete(Marker);
            RestorePending = false;
        }
        ClearStaging();
        RestorePending = false;
        return interrupted;
    }

    internal void Restore(string path, Action? afterFirst = null)
    {
        Check(!Exists(Staging));
        var incoming = new Archive(Directory.CreateDirectory(Path.Combine(Staging, "apres")).FullName);
        try
        {
            string pair = incoming.Extract(path);
            incoming.WithoutJournals();
            // Dernier accès SQLite aux fichiers actifs. Un WAL occupé bloque ici.
            foreach (string name in Bases)
            {
                using var db = Open(name);
                Standalone(db);
            }
            WithoutJournals();
            var old = Previous;
            Directory.CreateDirectory(Path.Combine(Staging, "avant"));
            foreach (string name in Bases)
                File.Copy(FileOf(name), old.FileOf(name));
            string expected = Pair();
            Check(old.Pair() == expected);
            using (var file = new FileStream(Marker + ".part", FileMode.CreateNew, FileAccess.Write))
            {
                file.Write(System.Text.Encoding.ASCII.GetBytes(expected));
                file.Flush(true);
            }
            File.Move(Marker + ".part", Marker);
            RestorePending = true;
            File.Move(incoming.FileOf("catalogue"), FileOf("catalogue"), true);
            afterFirst?.Invoke();
            File.Move(incoming.FileOf("images"), FileOf("images"), true);
            Check(Pair() == pair);
            ValidatePair();
            File.Delete(Marker);
        }
        finally { RecoverRestore(); }
    }
}
