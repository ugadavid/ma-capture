using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace MaCapture;

sealed partial class Workshop
{
    enum OutputFormat { Png, Jpeg, Clipboard }

    void Share(OutputFormat format)
    {
        if (draft == null || !editing || picture.IsMouseCaptured) return;
        FinishText();
        if (demo) { Notify("Démonstration · aucun fichier créé, aucune image copiée."); return; }

        long start = Stopwatch.GetTimestamp();
        bool copy = format == OutputFormat.Clipboard, jpeg = format == OutputFormat.Jpeg;
        string action = copy ? "copie image" : jpeg ? "export JPEG" : "export PNG";
        string last = "travail courant sélectionné";
        try
        {
            if (copy)
            {
                var image = original!.Render(draft.Marks);
                last = "image composée";
                ImageClipboard.Put(new WindowInteropHelper(Main).Handle, image);
                last = "image relue sous verrou";
            }
            else
            {
                var dialog = new SaveFileDialog
                {
                    Title = jpeg ? "Exporter en JPEG" : "Exporter en PNG",
                    Filter = jpeg ? "Image JPEG (*.jpg, *.jpeg)|*.jpg;*.jpeg" : "Image PNG (*.png)|*.png",
                    DefaultExt = jpeg ? ".jpg" : ".png",
                    FileName = ImageExport.Name(draft.Title) + (jpeg ? ".jpg" : ".png"),
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                    AddToRecent = false, RestoreDirectory = true, CreateTestFile = false, OverwritePrompt = true
                };
                var current = draft;
                if (dialog.ShowDialog(Main) != true)
                {
                    bool ok = draft == current && editing && Main.IsVisible;
                    log.Check(action, "aucune écriture", "sélecteur fermé avant composition", ok,
                        "aucune sortie lancée", start, cancelled: true);
                    Notify(ok ? "Export annulé." : "État de l’éditeur non confirmé.");
                    return;
                }
                if (draft != current) throw new InvalidOperationException();
                ExportFile(dialog.FileName, jpeg, start);
                return;
            }
            log.Check(action, "image complète", "format, dimensions et pixels conformes", true, last, start);
            Notify("Image copiée dans le presse-papiers.");
        }
        catch (Exception ex)
        {
            log.Check(action, "image complète", "sortie non confirmée", false, last, start, cause: ex);
            Notify(copy ? "Copie non confirmée. Réessaie quand le presse-papiers est libre."
                : "Export non confirmé. Vérifie le format et l’accès au fichier.");
        }
    }

    internal void ExportFile(string path, bool jpeg, long start, Action<string>? beforeCheck = null)
    {
        string action = jpeg ? "export JPEG" : "export PNG";
        string last = "destination choisie";
        try
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (jpeg ? ext is not (".jpg" or ".jpeg") : ext != ".png")
                throw new InvalidDataException();
            if (Path.GetFullPath(path).Equals(log.WorkPath, StringComparison.OrdinalIgnoreCase))
                throw new IOException();
            bool replace = File.Exists(path);
            var image = original!.Render(draft!.Marks);
            last = "image composée";
            ImageExport.Write(path, image, jpeg, replace, file =>
            {
                last = "fichier en place";
                beforeCheck?.Invoke(file);
            });
            log.Check(action, "image complète", "format, dimensions et pixels conformes", true,
                "fichier final décodé", start);
            Notify(jpeg ? "Image JPEG exportée." : "Image PNG exportée.");
        }
        catch (Exception ex)
        {
            log.Check(action, "image complète", "sortie non confirmée", false, last, start, cause: ex);
            Notify("Export non confirmé. Vérifie le format et l’accès au fichier.");
        }
    }
}

static class ImageExport
{
    internal static string Name(string title)
    {
        string name = string.Join(" ", title.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.TrimEntries |
            StringSplitOptions.RemoveEmptyEntries));
        if (name.Length > 120) name = name[..(char.IsHighSurrogate(name[119]) ? 119 : 120)];
        name = name.TrimEnd(' ', '.');
        if (name.Length == 0) return "Capture";
        return Regex.IsMatch(name.Split('.')[0].TrimEnd().ToUpperInvariant(),
            @"^(CON|AUX|PRN|NUL|CONIN\$|CONOUT\$|(?:COM|LPT)[1-9¹²³])$") ? "_" + name : name;
    }

    internal static void Write(string path, BitmapSource image, bool jpeg, bool replace, Action<string> beforeCheck)
    {
        BitmapEncoder encoder = jpeg ? new JpegBitmapEncoder { QualityLevel = 100 } : new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var buffer = new MemoryStream();
        encoder.Save(buffer);
        buffer.Position = 0;
        // Seule perte admise : celle de l’encodage JPEG du rendu courant en mémoire.
        var expected = jpeg ? Decode(buffer, true) : image;
        if (expected.PixelWidth != image.PixelWidth || expected.PixelHeight != image.PixelHeight)
            throw new InvalidDataException();

        string directory = Path.GetDirectoryName(path)!;
        string pending = Path.Combine(directory, Path.GetRandomFileName() + ".part");
        string previous = Path.Combine(directory, Path.GetRandomFileName() + ".prev");
        var file = new FileStream(pending, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (file)
            {
                buffer.Position = 0;
                buffer.CopyTo(file);
                file.Flush(true);
            }
            Verify(pending, expected, jpeg);
            if (replace) File.Replace(pending, path, previous);
            else File.Move(pending, path);
        }
        finally { File.Delete(pending); }

        try
        {
            beforeCheck(path);
            Verify(path, expected, jpeg);
        }
        catch
        {
            if (replace) File.Move(previous, path, true);
            throw;
        }
        if (replace) File.Delete(previous);
    }

    static BitmapSource Decode(Stream stream, bool jpeg)
    {
        var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        if (jpeg ? decoder is not JpegBitmapDecoder : decoder is not PngBitmapDecoder)
            throw new InvalidDataException();
        return decoder.Frames.Single();
    }

    internal static void Verify(string path, BitmapSource expected, bool jpeg)
    {
        using var file = File.OpenRead(path);
        var actual = Decode(file, jpeg);
        int width = expected.PixelWidth, height = expected.PixelHeight;
        if (actual.PixelWidth != width || actual.PixelHeight != height) throw new InvalidDataException();
        var a = new FormatConvertedBitmap(actual, PixelFormats.Bgra32, null, 0);
        var b = new FormatConvertedBitmap(expected, PixelFormats.Bgra32, null, 0);
        int stride = checked(width * 4);
        byte[] left = new byte[checked(stride * 32)], right = new byte[left.Length];
        for (int y = 0; y < height; y += 32)
        {
            var strip = new Int32Rect(0, y, width, Math.Min(32, height - y));
            a.CopyPixels(strip, left, stride, 0);
            b.CopyPixels(strip, right, stride, 0);
            if (!left.AsSpan().SequenceEqual(right)) throw new InvalidDataException();
        }
    }
}
