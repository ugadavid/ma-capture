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
                annotations_json TEXT NOT NULL DEFAULT '[]', miniature BLOB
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

    // Refuser un état que l'éditeur ne saurait restituer.
    const string Fields = """
        SELECT id, image_id, titre, date_capture, miniature,
               description='' AND commentaire='' AND categorie_id IS NULL AND favori=0
               AND NOT EXISTS
                   (SELECT 1 FROM CaptureTags WHERE capture_id=Captures.id), annotations_json
        FROM Captures
        """;

    static Sample Read(SqliteDataReader row)
    {
        if (!row.GetBoolean(5)) throw new InvalidDataException();
        var date = DateTime.ParseExact(row.GetString(3), "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        return new Sample(row.GetInt32(0), row.GetString(2), date, "", "", "", "", false, 0,
            Mark.Validate(JsonSerializer.Deserialize<Mark[]>(row.GetString(6), Mark.Json)))
            { ImageId = row.GetInt64(1), Thumbnail = (byte[])row[4] };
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
            items.Add(item with { Preview = WorkingPng.Decode(item.Thumbnail!).Image });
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

    internal byte[] Original(long imageId)
    {
        using var db = Open("images");
        using var sql = db.CreateCommand();
        sql.CommandText = "SELECT blob, sha256 FROM Images WHERE id=$id";
        sql.Parameters.AddWithValue("$id", imageId);
        using var row = sql.ExecuteReader();
        if (!row.Read() || row[0] is not byte[] bytes || row[1] is not byte[] hash ||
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

        sql.CommandText = "INSERT INTO Images(blob,sha256) VALUES($bytes,$hash) RETURNING id";
        sql.Parameters.AddWithValue("$bytes", bytes);
        return (long)(sql.ExecuteScalar() ?? throw new InvalidDataException());
    }

    internal void CheckImage(long imageId, byte[] bytes)
    {
        if (!Original(imageId).AsSpan().SequenceEqual(bytes)) throw new InvalidDataException();
    }

    static void CheckRecord(Sample? actual, Sample expected)
    {
        if (actual == null || actual.Id != expected.Id || actual.ImageId != expected.ImageId ||
            actual.Title != expected.Title || actual.Date != expected.Date ||
            !actual.Marks.SequenceEqual(expected.Marks) ||
            !actual.Thumbnail!.AsSpan().SequenceEqual(expected.Thumbnail)) throw new InvalidDataException();
    }

    internal Sample Write(Sample item)
    {
        long imageId = item.ImageId!.Value;
        using var db = Open("catalogue");
        using var tx = db.BeginTransaction();
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.Parameters.AddWithValue("$image", imageId);
        sql.Parameters.AddWithValue("$title", item.Title);
        sql.Parameters.AddWithValue("$preview", item.Thumbnail!);
        sql.Parameters.AddWithValue("$marks", JsonSerializer.Serialize(item.Marks, Mark.Json));
        if (item.Id == 0)
        {
            sql.CommandText = """
                INSERT INTO Captures(image_id,titre,date_capture,miniature,annotations_json)
                VALUES($image,$title,$date,$preview,$marks) RETURNING id
                """;
            sql.Parameters.AddWithValue("$date", item.Date.ToString("O", CultureInfo.InvariantCulture));
            int id = checked((int)(long)(sql.ExecuteScalar() ?? throw new InvalidDataException()));
            item = item with { Id = id };
        }
        else
        {
            sql.CommandText = """
                UPDATE Captures SET titre=$title, annotations_json=$marks, miniature=$preview
                WHERE id=$id AND image_id=$image
                """;
            sql.Parameters.AddWithValue("$id", item.Id);
            if (sql.ExecuteNonQuery() != 1) throw new InvalidDataException();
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
}
