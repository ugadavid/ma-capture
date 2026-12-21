using System.IO;
using Microsoft.Data.Sqlite;

namespace MaCapture;

sealed partial class Archive
{
    internal int HashReads { get; private set; }

    internal HashSet<long> ImageIds()
    {
        using var db = Open("images");
        using var sql = db.CreateCommand();
        sql.CommandText = "SELECT blob, sha256 FROM Images LIMIT 0";
        sql.ExecuteNonQuery();
        sql.CommandText = "SELECT id FROM Images";
        using var rows = sql.ExecuteReader();
        var ids = new HashSet<long>();
        while (rows.Read())
            if (rows.GetInt64(0) <= 0 || !ids.Add(rows.GetInt64(0))) throw new InvalidDataException();
        return ids;
    }

    internal void CheckIds(List<Sample> items)
    {
        using var db = Open("catalogue");
        using var sql = db.CreateCommand();
        sql.CommandText = "PRAGMA foreign_key_check";
        using (var errors = sql.ExecuteReader())
            if (errors.Read()) throw new InvalidDataException();
        var expected = items.ToDictionary(i => i.ImageId!.Value, i => i.Id);
        sql.CommandText = "SELECT id, image_id FROM Captures";
        using var rows = sql.ExecuteReader();
        while (rows.Read())
        {
            long id = rows.GetInt64(0), image = rows.GetInt64(1);
            if (id <= 0 || image <= 0 || !expected.Remove(image, out int wanted) || wanted != id)
                throw new InvalidDataException();
        }
        if (expected.Count != 0) throw new InvalidDataException();
    }

    internal long? MatchOrphan(HashSet<long> orphans, long? hint, WorkingPng png)
    {
        if (hint is long id && orphans.Contains(id) && Original(id).AsSpan().SequenceEqual(png.Bytes)) return id;
        using var db = Open("images");
        using var sql = db.CreateCommand();
        sql.CommandText = "SELECT sha256 FROM Images WHERE id=$id";
        var key = sql.Parameters.Add("$id", SqliteType.Integer);
        // Deux copies isolées strictement identiques sont interchangeables.
        // On ne déduit jamais de cette égalité l'identité d'une fiche.
        foreach (long candidate in orphans.Order())
        {
            if (candidate == hint) continue;
            key.Value = candidate;
            if (sql.ExecuteScalar() is not byte[] hash || hash.Length != 32) throw new InvalidDataException();
            HashReads++;
            if (Convert.ToHexString(hash) == png.Digest)
            {
                CheckImage(candidate, png.Bytes);
                return candidate;
            }
        }
        return null;
    }

    internal void Clean(List<Sample> items, HashSet<long> ids, HashSet<long> orphans)
    {
        // Relire les cibles avant toute suppression puis contrôler les effets durables.
        CheckIds(items);
        if (!ids.SetEquals(ImageIds())) throw new InvalidDataException();
        foreach (var item in items.Where(i => !ids.Contains(i.ImageId!.Value)).ToArray())
        {
            DeleteRecord(item);
            items.Remove(item);
        }
        if (orphans.Count != 0)
        {
            using var db = Open("images");
            using var tx = db.BeginTransaction();
            using var sql = db.CreateCommand();
            sql.Transaction = tx;
            sql.CommandText = "DELETE FROM Images WHERE id=$id";
            var key = sql.Parameters.Add("$id", SqliteType.Integer);
            foreach (long id in orphans)
            {
                key.Value = id;
                if (sql.ExecuteNonQuery() != 1) throw new InvalidDataException();
            }
            tx.Commit();
            ids.ExceptWith(orphans);
        }
        CheckIds(items);
        if (!ids.SetEquals(ImageIds())) throw new InvalidDataException();
    }
}

sealed partial class Workshop
{
    Sample? Recover(List<Sample> items, HashSet<long> ids, HashSet<long> orphans,
        WorkState? state, ref WorkingPng? png)
    {
        if (state == null && png == null) return null;
        if (png != null && state != null && state.Sha256 != png.Digest) throw new InvalidDataException();
        var linked = state?.CaptureId is int captureId
            ? items.Single(i => i.Id == captureId)
            : state?.ImageId is long imageId ? items.SingleOrDefault(i => i.ImageId == imageId) : null;
        if (linked != null && (state!.ImageId == null || linked.ImageId == state.ImageId) && linked.Date == state.DateCapture &&
            ids.Contains(linked.ImageId!.Value))
        {
            var bytes = archive.OpenRecord(linked);
            if (png == null) png = WorkingPng.Decode(bytes);
            if (png.Digest == state.Sha256 && png.Bytes.AsSpan().SequenceEqual(bytes))
            {
                if (linked.Size != (png.Image.PixelWidth, png.Image.PixelHeight, bytes.Length))
                    throw new InvalidDataException();
                var stored = WorkState.From(linked, png) with { CaptureId = state.CaptureId, ImageId = state.ImageId };
                if (!work.Tentative && stored.Same(state) && linked.Preview != null &&
                    png.Thumbnail(linked.Marks).AsSpan().SequenceEqual(linked.Thumbnail)) return null;
                return state.ApplyTo(linked);
            }
        }
        // Une modification ne peut jamais devenir une nouvelle capture par défaut.
        if (state?.CaptureId != null || !work.HasPng || png == null) throw new InvalidDataException();
        long? match = archive.MatchOrphan(orphans, state?.ImageId, png);
        if (match.HasValue) orphans.Remove(match.Value);
        var item = NewRecord(state?.DateCapture ?? work.PngDate) with { ImageId = match };
        return state?.ApplyTo(item) ?? item;
    }

    bool Resume(long start, Action<int>? progress = null)
    {
        string stage = "contrôle demandé";
        int reads = archive.OriginalReads, hashes = archive.HashReads;
        try
        {
            if (archive.RecoverRestore())
            {
                initialized = false;
                log.Check("reprise restauration ZIP", "paire antérieure", "deux empreintes vérifiées",
                    true, "retour terminé", start);
            }
            var (state, png) = work.Inspect();
            if (initialized && state == null && png == null) return false;
            initialized = false;
            stage = "provisoire examiné";
            archive.Initialize(state != null || png != null);
            var items = archive.Library();
            archive.CheckIds(items);
            stage = "identifiants du catalogue vérifiés";
            progress?.Invoke(1);
            var ids = archive.ImageIds();
            stage = "identifiants des deux bases lus";
            progress?.Invoke(2);
            var orphans = ids.Except(items.Select(i => i.ImageId!.Value)).ToHashSet();
            var recovered = Recover(items, ids, orphans, state, ref png);
            if (png != null && !work.Intact(png)) throw new InvalidDataException();
            stage = "travail identifié";
            int missing = items.Count(i => !ids.Contains(i.ImageId!.Value));
            int removed = orphans.Count;
            if (!work.Tentative && (missing != 0 || removed != 0)) archive.Clean(items, ids, orphans);
            else items.RemoveAll(i => !ids.Contains(i.ImageId!.Value));
            stage = "références contrôlées";
            string result = work.Tentative ? "écriture interrompue, purge différée" :
                $"fiches retirées {missing}, images retirées {removed}";
            log.Check("contrôle au démarrage", "références vérifiées", result +
                $", lectures SHA seuls {archive.HashReads - hashes}, originaux {archive.OriginalReads - reads}",
                true, stage, start);
            if (png != null && recovered == null)
            {
                stage = "paire vérifiée";
                work.Clear(png);
                log.Check("reprise", "paire exacte sans provisoire", "reliquat retiré", true, stage, start);
            }
            records.Clear();
            records.AddRange(items);
            initialized = true;
            progress?.Invoke(3);
            if (recovered == null) return false;
            work.RememberRecovery(recovered);
            OpenImage(png!, recovered, "Travail retrouvé", start);
            ConfirmDiscard(() => ShowBar(Stopwatch.GetTimestamp()), true);
        }
        catch (Exception ex)
        {
            initialized = false;
            log.Check("reprise", "bases et travail lisibles", "contrôle impossible", false, stage, start, cause: ex);
            progress?.Invoke(-1);
            CaptureError("Vérification des bases ou du travail en cours impossible. Vérifie leur accès avant de réessayer.");
        }
        return true;
    }
}
