using System.IO;
using System.Text.Json;

namespace MaCapture;

// Le titre est le seul champ modifiable de la fiche réelle à ce jalon.
sealed record WorkState(int? CaptureId, long? ImageId, string Titre, DateTime DateCapture, string Sha256);

sealed class WorkFiles(string pngPath)
{
    static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    readonly string path = Path.ChangeExtension(pngPath, ".json");
    WorkState? last;
    internal bool HasPng { get; set; }

    WorkState? Read()
    {
        try
        {
            return JsonSerializer.Deserialize<WorkState>(File.ReadAllBytes(path), Json) ?? throw new InvalidDataException();
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    internal WorkState? Inspect() => last = Read();

    internal void Write(Sample item, WorkingPng png)
    {
        var state = new WorkState(item.Id == 0 ? null : item.Id, item.ImageId, item.Title, item.Date, png.Digest);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string pending = path + "." + Path.GetRandomFileName() + ".part";
        var file = new FileStream(pending, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (file)
            {
                JsonSerializer.Serialize(file, state, Json);
                file.Flush(true);
            }
            if (Read() != last) throw new InvalidDataException();
            File.Move(pending, path, overwrite: last != null);
            last = state;
            if (Read() != state) throw new InvalidDataException();
        }
        finally { File.Delete(pending); }
    }

    internal bool Intact(WorkingPng png)
    {
        try { return Read() == last && (!HasPng || png.Unchanged(pngPath)); }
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
