using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;

namespace MaCapture;

sealed class Archive(string directory)
{
    SqliteConnection Open(string name, bool create = false)
    {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(directory, name + ".db"),
            Mode = create ? SqliteOpenMode.ReadWriteCreate : SqliteOpenMode.ReadWrite,
            Pooling = false, ForeignKeys = true, DefaultTimeout = 1
        }.ToString());
        try
        {
            db.Open();
            using var check = db.CreateCommand();
            check.CommandText = "PRAGMA foreign_keys";
            if (check.ExecuteScalar() is not 1L) throw new InvalidDataException();
            return db;
        }
        catch { db.Dispose(); throw; }
    }

    internal void Initialize()
    {
        Directory.CreateDirectory(directory);
        using (var images = Open("images", true))
        using (var schema = images.CreateCommand())
        {
            schema.CommandText = """
                CREATE TABLE IF NOT EXISTS Images(
                    id INTEGER PRIMARY KEY, blob BLOB NOT NULL,
                    sha256 BLOB NOT NULL CHECK(length(sha256)=32)
                ) STRICT;
                """;
            schema.ExecuteNonQuery();
        }
        using var db = Open("catalogue", true);
        using var sql = db.CreateCommand();
        sql.CommandText = """
            CREATE TABLE IF NOT EXISTS Categories(id INTEGER PRIMARY KEY, nom TEXT NOT NULL UNIQUE);
            CREATE TABLE IF NOT EXISTS Tags(id INTEGER PRIMARY KEY, nom TEXT NOT NULL UNIQUE);
            CREATE TABLE IF NOT EXISTS Captures(
                id INTEGER PRIMARY KEY, image_id INTEGER NOT NULL UNIQUE,
                titre TEXT NOT NULL, date_capture TEXT NOT NULL,
                description TEXT NOT NULL DEFAULT '', commentaire TEXT NOT NULL DEFAULT '',
                categorie_id INTEGER REFERENCES Categories(id),
                favori INTEGER NOT NULL DEFAULT 0 CHECK(favori IN (0,1)),
                annotations_json TEXT NOT NULL DEFAULT '[]', miniature BLOB,
                largeur INTEGER NOT NULL, hauteur INTEGER NOT NULL, octets_png INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS CaptureTags(
                capture_id INTEGER NOT NULL REFERENCES Captures(id) ON DELETE CASCADE,
                tag_id INTEGER NOT NULL REFERENCES Tags(id),
                PRIMARY KEY(capture_id, tag_id)
            );
            PRAGMA foreign_key_check;
            """;
        using var errors = sql.ExecuteReader();
        if (errors.Read()) throw new InvalidDataException();
    }

    const string Fields = """
        SELECT id, image_id, titre, date_capture, miniature, annotations_json,
               description, commentaire, favori,
               coalesce((SELECT nom FROM Categories WHERE id=categorie_id), ''),
               coalesce((SELECT group_concat(t.nom, ', ' ORDER BY ct.rowid)
                         FROM CaptureTags ct JOIN Tags t ON t.id=ct.tag_id
                         WHERE ct.capture_id=Captures.id), ''), largeur, hauteur, octets_png
        FROM Captures
        """;

    static Sample Read(SqliteDataReader row)
    {
        var date = DateTime.ParseExact(row.GetString(3), "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        return new Sample(row.GetInt32(0), row.GetString(2), date, row.GetString(9), row.GetString(10),
            row.GetString(6), row.GetString(7), row.GetBoolean(8), 0,
            Mark.Validate(JsonSerializer.Deserialize<Mark[]>(row.GetString(5), Mark.Json)))
            {
                ImageId = row.GetInt64(1), Thumbnail = row[4] as byte[],
                Size = (row.GetInt32(11), row.GetInt32(12), row.GetInt32(13))
            };
    }

    internal string[] Names(bool tags)
    {
        using var db = Open("catalogue");
        using var sql = db.CreateCommand();
        sql.CommandText = tags ? "SELECT nom FROM Tags" : "SELECT nom FROM Categories";
        using var rows = sql.ExecuteReader();
        var names = new List<string>();
        while (rows.Read()) names.Add(rows.GetString(0));
        return names.Order().ToArray();
    }

    internal void SaveName(bool tags, string? previous, string name)
    {
        string table = tags ? "Tags" : "Categories";
        using var db = Open("catalogue");
        using var tx = db.BeginTransaction();
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.Parameters.AddWithValue("$name", name);
        if (previous != null) sql.Parameters.AddWithValue("$previous", previous);
        sql.CommandText = previous == null
            ? $"INSERT INTO {table}(nom) VALUES($name) RETURNING id"
            : $"UPDATE {table} SET nom=$name WHERE nom=$previous RETURNING id";
        if (sql.ExecuteScalar() is not long id) throw new InvalidDataException();
        sql.CommandText = $"SELECT id FROM {table} WHERE nom=$name";
        if (!id.Equals(sql.ExecuteScalar())) throw new InvalidDataException();
        tx.Commit();
    }

    static bool ReadFavorite(SqliteCommand sql)
    {
        sql.CommandText = "SELECT favori FROM Captures WHERE id=$id AND image_id=$image";
        return sql.ExecuteScalar() switch { 0L => false, 1L => true, _ => throw new InvalidDataException() };
    }

    internal bool Favorite(Sample item, bool toggle = false)
    {
        using var db = Open("catalogue");
        using var sql = db.CreateCommand();
        sql.Parameters.AddWithValue("$id", item.Id);
        sql.Parameters.AddWithValue("$image", item.ImageId);
        if (toggle)
        {
            using var tx = db.BeginTransaction();
            sql.Transaction = tx;
            sql.Parameters.AddWithValue("$before", item.Favorite);
            sql.CommandText = """
                UPDATE Captures SET favori=1-favori
                WHERE id=$id AND image_id=$image AND favori=$before
                """;
            if (sql.ExecuteNonQuery() != 1 || ReadFavorite(sql) == item.Favorite) throw new InvalidDataException();
            tx.Commit();
            sql.Transaction = null;
        }
        return ReadFavorite(sql);
    }

    internal List<Sample> Library()
    {
        using var db = Open("catalogue");
        using var sql = db.CreateCommand();
        sql.CommandText = Fields + " ORDER BY id DESC";
        using var rows = sql.ExecuteReader();
        var items = new List<Sample>();
        while (rows.Read())
        {
            var item = Read(rows);
            if (item.Thumbnail != null)
            {
                try { item = item with { Preview = WorkingPng.Decode(item.Thumbnail).Image }; }
                catch (Exception ex) when (ex is FileFormatException or NotSupportedException or IOException or ArgumentException)
                {
                    // L’aperçu est facultatif. Ne pas aller chercher l’original en parcourant les fiches.
                }
            }
            items.Add(item);
        }
        return items;
    }

    static Sample? ByImage(SqliteConnection db, long imageId, SqliteTransaction? tx = null)
    {
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = Fields + " WHERE image_id=$image";
        sql.Parameters.AddWithValue("$image", imageId);
        using var row = sql.ExecuteReader();
        return row.Read() ? Read(row) : null;
    }

    internal Sample? Linked(long imageId)
    {
        using var db = Open("catalogue");
        return ByImage(db, imageId);
    }

    internal int OriginalReads { get; private set; }

    internal byte[] OpenRecord(Sample item)
    {
        long id = item.ImageId!.Value;
        CheckRecord(Linked(id), item);
        return Original(id);
    }

    internal byte[] Original(long imageId)
    {
        using var db = Open("images");
        using var sql = db.CreateCommand();
        sql.CommandText = "SELECT blob, sha256 FROM Images WHERE id=$id";
        sql.Parameters.AddWithValue("$id", imageId);
        using var row = sql.ExecuteReader();
        if (!row.Read()) throw new InvalidDataException();
        OriginalReads++;
        if (row[0] is not byte[] bytes || row[1] is not byte[] hash ||
            !SHA256.HashData(bytes).AsSpan().SequenceEqual(hash)) throw new InvalidDataException();
        return bytes;
    }

    internal long InsertImage(byte[] bytes)
    {
        using var db = Open("images");
        using var sql = db.CreateCommand();
        var hash = SHA256.HashData(bytes);
        // Arrêt entre le commit du PNG et l'écriture de son ID dans le JSON.
        sql.CommandText = "SELECT id FROM Images WHERE sha256=$hash";
        sql.Parameters.AddWithValue("$hash", hash);
        using (var rows = sql.ExecuteReader())
            while (rows.Read())
            {
                long id = rows.GetInt64(0);
                if (Linked(id) == null && Original(id).AsSpan().SequenceEqual(bytes)) return id;
            }

        // SQLite peut réutiliser l'identifiant d'une image supprimée avant sa fiche.
        using var tx = db.BeginTransaction();
        sql.Transaction = tx;
        sql.CommandText = "INSERT INTO Images(blob,sha256) VALUES($bytes,$hash) RETURNING id";
        sql.Parameters.AddWithValue("$bytes", bytes);
        long inserted = (long)(sql.ExecuteScalar() ?? throw new InvalidDataException());
        if (Linked(inserted) != null) throw new InvalidDataException();
        tx.Commit();
        return inserted;
    }

    internal void CheckImage(long imageId, byte[] bytes)
    {
        if (!Original(imageId).AsSpan().SequenceEqual(bytes)) throw new InvalidDataException();
    }

    static void CheckRecord(Sample? actual, Sample expected)
    {
        if (actual == null || actual.Id != expected.Id || actual.ImageId != expected.ImageId ||
            actual.Size != expected.Size || actual.Title != expected.Title || actual.Date != expected.Date || actual.Favorite != expected.Favorite ||
            actual.Description != expected.Description || actual.Comment != expected.Comment ||
            actual.Category != expected.Category || actual.Tags != expected.Tags ||
            !actual.Marks.SequenceEqual(expected.Marks) ||
            (actual.Thumbnail == null) != (expected.Thumbnail == null) ||
            !actual.Thumbnail.AsSpan().SequenceEqual(expected.Thumbnail)) throw new InvalidDataException();
    }

    internal Sample Write(Sample item)
    {
        long imageId = item.ImageId!.Value;
        using var db = Open("catalogue");
        using var tx = db.BeginTransaction();
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        long Resolve(string table, string name)
        {
            using var lookup = db.CreateCommand();
            lookup.Transaction = tx;
            lookup.Parameters.AddWithValue("$name", name);
            lookup.CommandText = $"INSERT INTO {table}(nom) VALUES($name) ON CONFLICT(nom) DO NOTHING";
            lookup.ExecuteNonQuery();
            lookup.CommandText = $"SELECT id FROM {table} WHERE nom=$name";
            return (long)(lookup.ExecuteScalar() ?? throw new InvalidDataException());
        }

        sql.Parameters.AddWithValue("$image", imageId);
        sql.Parameters.AddWithValue("$title", item.Title);
        sql.Parameters.AddWithValue("$description", item.Description);
        sql.Parameters.AddWithValue("$comment", item.Comment);
        sql.Parameters.AddWithValue("$category", item.Category == "" ? DBNull.Value : Resolve("Categories", item.Category));
        sql.Parameters.AddWithValue("$preview", item.Thumbnail!);
        sql.Parameters.AddWithValue("$marks", JsonSerializer.Serialize(item.Marks, Mark.Json));
        if (item.Id == 0)
        {
            sql.Parameters.AddWithValue("$width", item.Size.Width);
            sql.Parameters.AddWithValue("$height", item.Size.Height);
            sql.Parameters.AddWithValue("$bytes", item.Size.Bytes);
            sql.CommandText = """
                INSERT INTO Captures(image_id,titre,date_capture,miniature,annotations_json,
                                     description,commentaire,categorie_id,largeur,hauteur,octets_png)
                VALUES($image,$title,$date,$preview,$marks,$description,$comment,$category,$width,$height,$bytes) RETURNING id
                """;
            sql.Parameters.AddWithValue("$date", item.Date.ToString("O", CultureInfo.InvariantCulture));
            int id = checked((int)(long)(sql.ExecuteScalar() ?? throw new InvalidDataException()));
            item = item with { Id = id };
        }
        else
        {
            sql.CommandText = """
                UPDATE Captures SET titre=$title, annotations_json=$marks, miniature=$preview,
                    description=$description, commentaire=$comment, categorie_id=$category
                WHERE id=$id AND image_id=$image
                """;
            sql.Parameters.AddWithValue("$id", item.Id);
            if (sql.ExecuteNonQuery() != 1) throw new InvalidDataException();
        }
        using var links = db.CreateCommand();
        links.Transaction = tx;
        links.Parameters.AddWithValue("$id", item.Id);
        links.CommandText = "DELETE FROM CaptureTags WHERE capture_id=$id";
        links.ExecuteNonQuery();
        links.CommandText = "INSERT INTO CaptureTags(capture_id,tag_id) VALUES($id,$tag)";
        var tag = links.Parameters.Add("$tag", SqliteType.Integer);
        foreach (var name in item.Keywords)
        {
            tag.Value = Resolve("Tags", name);
            if (links.ExecuteNonQuery() != 1) throw new InvalidDataException();
        }
        CheckRecord(ByImage(db, imageId, tx), item);
        tx.Commit();
        return item;
    }

    internal void Verify(Sample expected, byte[] bytes)
    {
        long id = expected.ImageId!.Value;
        CheckRecord(Linked(id), expected);
        CheckImage(id, bytes);
    }

    internal void DeleteImage(Sample item)
    {
        long id = item.ImageId!.Value;
        CheckRecord(Linked(id), item);
        using var db = Open("images");
        using var tx = db.BeginTransaction();
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.Parameters.AddWithValue("$id", id);
        sql.CommandText = "DELETE FROM Images WHERE id=$id";
        if (sql.ExecuteNonQuery() != 1) throw new InvalidDataException();
        sql.CommandText = "SELECT 1 FROM Images WHERE id=$id";
        if (sql.ExecuteScalar() != null) throw new InvalidDataException();
        tx.Commit();
    }

    internal void DeleteRecord(Sample item)
    {
        using var db = Open("catalogue");
        using var tx = db.BeginTransaction();
        CheckRecord(ByImage(db, item.ImageId!.Value, tx), item);
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.Parameters.AddWithValue("$id", item.Id);
        sql.Parameters.AddWithValue("$image", item.ImageId);
        sql.CommandText = "DELETE FROM Captures WHERE id=$id AND image_id=$image";
        if (sql.ExecuteNonQuery() != 1) throw new InvalidDataException();
        sql.CommandText = """
            SELECT 1 FROM Captures WHERE id=$id OR image_id=$image
            UNION ALL SELECT 1 FROM CaptureTags WHERE capture_id=$id
            """;
        if (sql.ExecuteScalar() != null) throw new InvalidDataException();
        tx.Commit();
    }
}
