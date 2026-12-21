using System.IO;
using System.Text.Json;

namespace MaCapture;

sealed record WorkState(int? CaptureId, long? ImageId, string Titre, DateTime DateCapture, string Sha256, Mark[] Annotations,
    string Description, string Commentaire, string Categorie, string Tags)
{
    internal static WorkState From(Sample item, WorkingPng png) =>
        new(item.Id == 0 ? null : item.Id, item.ImageId, item.Title, item.Date, png.Digest, item.Marks,
            item.Description, item.Comment, item.Category, item.Tags);

    internal Sample ApplyTo(Sample item) => item with
    {
        Title = Titre, Marks = Annotations, Description = Description, Comment = Commentaire,
        Category = Categorie, Tags = Tags
    };


    internal bool Same(WorkState? other) => other != null && Annotations.SequenceEqual(other.Annotations)
        && this == (other with { Annotations = Annotations });
}

sealed class WorkFiles(string originalPath)
{
    readonly string pngPath = originalPath;
    readonly string path = Path.ChangeExtension(originalPath, ".json");
    WorkState? last;
    Sample? recoveredItem;
    byte[]? committed;
    readonly Dictionary<string, byte[]> parts = new();
    string activePng = originalPath;
    internal bool HasPng { get; set; }
    internal bool Tentative { get; private set; }
    internal DateTime PngDate => File.GetLastWriteTime(activePng);

    byte[]? Read()
    {
        try { return File.ReadAllBytes(path); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    static WorkState? Parse(byte[] bytes)
    {
        try
        {
            var state = JsonSerializer.Deserialize<WorkState>(bytes, Mark.Json) ?? throw new InvalidDataException();
            Mark.Validate(state.Annotations);
            if (state.Titre == null || state.Description == null || state.Commentaire == null ||
                state.Categorie == null || state.Tags == null || state.DateCapture == default ||
                state.Sha256?.Length != 64 || state.CaptureId <= 0 || state.ImageId <= 0) return null;
            return state;
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException) { return null; }
    }

    bool Unchanged()
    {
        var current = Read();
        return (current == null) == (committed == null) && current.AsSpan().SequenceEqual(committed)
            && parts.All(p => File.ReadAllBytes(p.Key).AsSpan().SequenceEqual(p.Value));
    }

    // Le renommage seul valide une écriture. Un fragment complet peut être proposé,
    // jamais substitué à un JSON final valide ni utilisé seul pour constater un succès.
    internal (WorkState? State, WorkingPng? Png) Inspect()
    {
        recoveredItem = null;
        parts.Clear();
        activePng = pngPath;
        committed = Read();
        last = committed == null ? null : Parse(committed);
        Tentative = committed != null && last == null;
        string[] files;
        try { files = Directory.GetFiles(Path.GetDirectoryName(path)!, "capture-en-cours.*.part"); }
        catch (DirectoryNotFoundException) { files = []; }
        foreach (var file in files.OrderByDescending(File.GetLastWriteTimeUtc))
        {
            if (file.StartsWith(path + ".", StringComparison.OrdinalIgnoreCase))
            {
                var bytes = parts[file] = File.ReadAllBytes(file);
                if (last == null)
                {
                    Tentative = true;
                    last = Parse(bytes);
                }
                else if (Parse(bytes) is WorkState other &&
                    (other.DateCapture != last.DateCapture || other.Sha256 != last.Sha256 ||
                     other.CaptureId != last.CaptureId && other.CaptureId != null && last.CaptureId != null))
                    throw new InvalidDataException();
            }
            else if (file.StartsWith(pngPath + ".", StringComparison.OrdinalIgnoreCase))
            {
                if (activePng != pngPath || WorkingPng.Open(pngPath) != null) throw new InvalidDataException();
                activePng = file;
                Tentative = true;
            }
        }
        var png = WorkingPng.Open(activePng);
        HasPng = png != null;
        if (Tentative && !HasPng && last == null) throw new InvalidDataException();
        return (last, png);
    }

    internal void Write(Sample item, WorkingPng png)
    {
        var state = WorkState.From(item, png);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string pending = path + "." + Path.GetRandomFileName() + ".part";
        var bytes = JsonSerializer.SerializeToUtf8Bytes(state, Mark.Json);
        var file = new FileStream(pending, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (file)
            {
                file.Write(bytes);
                file.Flush(true);
            }
            if (!Unchanged()) throw new InvalidDataException();
            File.Move(pending, path, overwrite: committed != null);
            committed = bytes;
            last = state;
            recoveredItem = null;
            if (!Unchanged()) throw new InvalidDataException();
        }
        finally { File.Delete(pending); }
    }

    internal void RememberRecovery(Sample item) => recoveredItem = item;

    internal bool Matches(Sample item, WorkingPng png) =>
        (item == recoveredItem || WorkState.From(item, png).Same(last)) && Intact(png);

    internal bool Intact(WorkingPng png)
    {
        try { return Unchanged() && (!HasPng || png.Unchanged(activePng)); }
        catch (Exception) { return false; }
    }

    internal void Clear(WorkingPng png)
    {
        if (!Intact(png)) throw new InvalidDataException();
        foreach (string part in parts.Keys) File.Delete(part);
        parts.Clear();
        // Laisser le marqueur d'image en dernier pour reconnaître une purge interrompue.
        if (HasPng)
        {
            if (committed != null)
            {
                // Ne pas commencer un abandon avec un JSON verrouillé.
                using var check = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            png.Discard(activePng);
            activePng = pngPath;
            HasPng = false;
        }
        if (committed != null) File.Delete(path);
        if (Read() != null || WorkingPng.Open(pngPath) != null) throw new IOException();
        recoveredItem = null;
        committed = null;
        Tentative = false;
        last = null;
    }
}
