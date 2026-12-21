using Microsoft.Data.Sqlite;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;

namespace MaCapture;

sealed partial class Archive
{
    static readonly string[] Bases = ["catalogue", "images"];
    string FileOf(string name) => Path.Combine(directory, name + ".db");

    static string Digest(string path)
    {
        using var file = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(file));
    }

    // Le commentaire ZIP lie les deux fichiers, même si deux bibliothèques
    // réutilisent les mêmes identifiants, dimensions et tailles de PNG.
    string Pair() => Digest(FileOf("catalogue")) + Digest(FileOf("images"));

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidDataException();
    }

    static List<(string, string, string, string?)> Schema(SqliteConnection db)
    {
        using var sql = db.CreateCommand();
        sql.CommandText = "SELECT type,name,tbl_name,sql FROM sqlite_schema ORDER BY type,name";
        using var rows = sql.ExecuteReader();
        var result = new List<(string, string, string, string?)>();
        while (rows.Read())
            result.Add((rows.GetString(0), rows.GetString(1), rows.GetString(2), rows[3] as string));
        return result;
    }

    internal void ValidatePair()
    {
        var temp = Directory.CreateTempSubdirectory("MaCapture-");
        try
        {
            var reference = new Archive(temp.FullName);
            reference.Initialize();
            foreach (string name in Bases)
            {
                using var expected = reference.Open(name);
                using var db = Open(name);
                using var sql = db.CreateCommand();
                sql.CommandText = "PRAGMA trusted_schema=OFF; PRAGMA query_only=ON";
                sql.ExecuteNonQuery();
                Check(Schema(db).SequenceEqual(Schema(expected)));
                sql.CommandText = "PRAGMA integrity_check";
                Check(sql.ExecuteScalar() is "ok");
                sql.CommandText = "PRAGMA page_size";
                long size = (long)sql.ExecuteScalar()!;
                sql.CommandText = "PRAGMA page_count";
                Check(checked(size * (long)sql.ExecuteScalar()!) == new FileInfo(FileOf(name)).Length);
                if (name == "catalogue")
                {
                    sql.CommandText = """
                        SELECT 1 FROM Captures WHERE typeof(image_id)<>'integer' OR typeof(titre)<>'text'
                            OR typeof(description)<>'text' OR typeof(commentaire)<>'text'
                            OR typeof(date_capture)<>'text' OR typeof(annotations_json)<>'text'
                            OR typeof(miniature) NOT IN ('blob','null') OR typeof(favori)<>'integer'
                            OR typeof(largeur)<>'integer' OR typeof(hauteur)<>'integer'
                            OR typeof(octets_png)<>'integer'
                            OR max(largeur,hauteur,octets_png)>2147483647 OR min(largeur,hauteur,octets_png)<1
                        UNION ALL SELECT 1 FROM Tags WHERE id<=0 OR typeof(nom)<>'text' OR trim(nom)='' OR instr(nom,',')
                        UNION ALL SELECT 1 FROM Categories WHERE id<=0 OR typeof(nom)<>'text' OR trim(nom)=''
                        """;
                    Check(sql.ExecuteScalar() == null);
                }
            }
        }
        finally { temp.Delete(true); }

        var items = Library();
        CheckIds(items);
        Check(ImageIds().SetEquals(items.Select(i => i.ImageId!.Value)));
        foreach (var item in items)
        {
            Check(item.Thumbnail == null || item.Preview != null);
            var png = WorkingPng.Decode(Original(item.ImageId!.Value));
            Check(item.Size == (png.Image.PixelWidth, png.Image.PixelHeight, png.Bytes.Length));
        }
    }

    static void Standalone(SqliteConnection db)
    {
        using var sql = db.CreateCommand();
        sql.CommandText = "PRAGMA journal_mode=DELETE";
        Check(sql.ExecuteScalar() is "delete");
    }

    // Seul le fil UI écrit. Pas de boucle modale ni d'attente asynchrone entre les copies.
    void Snapshot(Archive copy)
    {
        foreach (string name in Bases)
        {
            using var source = Open(name);
            using var target = copy.Open(name, true);
            source.BackupDatabase(target);
            Standalone(target);
        }
    }

    internal void Backup(string path, Action<string>? beforeCheck = null)
    {
        Check(Path.GetExtension(path).Equals(".zip", StringComparison.OrdinalIgnoreCase));
        bool replace = File.Exists(path);
        string folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        string part = Path.Combine(folder, Path.GetRandomFileName() + ".part");
        string previous = part + ".old";
        var temp = Directory.CreateTempSubdirectory("MaCapture-");
        try
        {
            var copy = new Archive(temp.FullName);
            Snapshot(copy);
            string pair = copy.Pair();
            using (var file = new FileStream(part, FileMode.CreateNew, FileAccess.Write))
            {
                using (var zip = new ZipArchive(file, ZipArchiveMode.Create, true))
                {
                    zip.Comment = pair;
                    foreach (string name in Bases)
                        zip.CreateEntryFromFile(copy.FileOf(name), name + ".db", CompressionLevel.Fastest);
                }
                file.Flush(true);
            }
            beforeCheck?.Invoke(part);
            var read = new Archive(temp.CreateSubdirectory("verification").FullName);
            Check(read.Extract(part) == pair);
            string hash = Digest(part);
            if (replace) File.Replace(part, path, previous);
            else File.Move(part, path);
            try { Check(Digest(path) == hash); }
            catch
            {
                if (replace) File.Move(previous, path, true);
                else File.Delete(path);
                throw;
            }
            if (replace) File.Delete(previous);
        }
        finally
        {
            temp.Delete(true);
            File.Delete(part);
        }
    }

    // ZipArchive utilise les noms du répertoire central. Vérifier également
    // les en-têtes locaux contigus, sans jamais utiliser un nom fourni comme chemin.
    static long LocalHeader(BinaryReader reader, long offset, ZipArchiveEntry entry)
    {
        reader.BaseStream.Position = offset;
        Check(reader.ReadUInt32() == 0x04034b50);
        reader.ReadUInt16();
        Check((reader.ReadUInt16() & ~0x806) == 0 && reader.ReadUInt16() is 0 or 8);
        reader.ReadUInt32();
        Check(reader.ReadUInt32() == entry.Crc32);
        uint compressed = reader.ReadUInt32(), size = reader.ReadUInt32();
        Check((compressed == entry.CompressedLength || compressed == uint.MaxValue) &&
              (size == entry.Length || size == uint.MaxValue));
        int length = reader.ReadUInt16(), extra = reader.ReadUInt16();
        Check(length == entry.FullName.Length &&
            reader.ReadBytes(length).SequenceEqual(System.Text.Encoding.ASCII.GetBytes(entry.FullName)));
        return checked(reader.BaseStream.Position + extra + entry.CompressedLength);
    }

    // CRC-32 du ZIP, indépendant du SHA-256 qui lie les deux bases.
    static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(index =>
    {
        uint value = (uint)index;
        for (int bit = 0; bit < 8; bit++)
            value = (value >> 1) ^ ((value & 1) == 0 ? 0u : 0xedb88320u);
        return value;
    }).ToArray();

    string Extract(string path)
    {
        using var file = File.OpenRead(path);
        using var reader = new BinaryReader(file);
        // Fin unique, sans données en queue. Le commentaire fait deux SHA-256 en hexadécimal.
        Check(file.Length >= 22 + 128);
        file.Position = file.Length - 22 - 128;
        Check(reader.ReadUInt32() == 0x06054b50 && reader.ReadUInt32() == 0 &&
              reader.ReadUInt16() == 2 && reader.ReadUInt16() == 2);
        file.Position = 0;
        using var zip = new ZipArchive(file, ZipArchiveMode.Read);
        Check(zip.Entries.Count == 2 && zip.Comment.Length == 128);
        long offset = 0;
        var remaining = Bases.ToHashSet();
        foreach (var entry in zip.Entries)
        {
            string name = remaining.Single(n => entry.FullName == n + ".db");
            remaining.Remove(name);
            Check(entry.Length > 0 && (entry.ExternalAttributes & 0x410) == 0 &&
                  (entry.ExternalAttributes >> 16 & 0xf000) is 0 or 0x8000);
            offset = LocalHeader(reader, offset, entry);
            using var input = entry.Open();
            using var output = new FileStream(FileOf(name), FileMode.CreateNew, FileAccess.Write);
            byte[] buffer = new byte[81920];
            uint crc = uint.MaxValue;
            int count;
            while ((count = input.Read(buffer)) != 0)
            {
                Check(count <= entry.Length - output.Position);
                for (int i = 0; i < count; i++)
                    crc = (crc >> 8) ^ CrcTable[(byte)(crc ^ buffer[i])];
                output.Write(buffer, 0, count);
            }
            Check(output.Position == entry.Length && ~crc == entry.Crc32);
            output.Flush(true);
        }
        file.Position = offset;
        Check(reader.ReadUInt32() == 0x02014b50 && Pair() == zip.Comment);
        ValidatePair();
        return zip.Comment;
    }
}
