using System.IO;
using System.Text.Json;

namespace MaCapture;

sealed record WorkState(int? CaptureId, long? ImageId, string Titre, DateTime DateCapture, string Sha256, Mark[] Annotations)
{
    internal bool Same(WorkState? other) => other != null && Annotations.SequenceEqual(other.Annotations)
        && this == (other with { Annotations = Annotations });
}

sealed class WorkFiles(string pngPath)
{
    readonly string path = Path.ChangeExtension(pngPath, ".json");
    WorkState? last;
    internal bool HasPng { get; set; }

    WorkState? Read()
    {
        try
        {
            var state = JsonSerializer.Deserialize<WorkState>(File.ReadAllBytes(path), Mark.Json) ?? throw new InvalidDataException();
            Mark.Validate(state.Annotations);
            return state;
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    bool Unchanged() => last == null ? Read() == null : last.Same(Read());

    internal WorkState? Inspect() => last = Read();

    internal void Write(Sample item, WorkingPng png)
    {
        var state = new WorkState(item.Id == 0 ? null : item.Id, item.ImageId, item.Title, item.Date, png.Digest, item.Marks);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string pending = path + "." + Path.GetRandomFileName() + ".part";
        var file = new FileStream(pending, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (file)
            {
                JsonSerializer.Serialize(file, state, Mark.Json);
                file.Flush(true);
            }
            if (!Unchanged()) throw new InvalidDataException();
            File.Move(pending, path, overwrite: last != null);
            last = state;
            if (!Unchanged()) throw new InvalidDataException();
        }
        finally { File.Delete(pending); }
    }

    internal bool Intact(WorkingPng png)
    {
        try { return Unchanged() && (!HasPng || png.Unchanged(pngPath)); }
        catch (Exception) { return false; }
    }

    internal void Clear(WorkingPng png)
    {
        if (!Intact(png)) throw new InvalidDataException();
        // Laisser le marqueur d'image en dernier pour reconnaître une purge interrompue.
        if (HasPng)
        {
            if (last != null)
            {
                // Ne pas commencer un abandon avec un JSON verrouillé.
                using var check = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            png.Discard(pngPath);
            HasPng = false;
        }
        if (last != null) File.Delete(path);
        if (Read() != null || WorkingPng.Open(pngPath) != null) throw new IOException();
        last = null;
    }
}
