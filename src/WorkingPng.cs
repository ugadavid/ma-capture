using System.IO;
using System.Windows.Media.Imaging;

namespace MaCapture;

sealed record WorkingPng(byte[] Bytes, BitmapSource Image)
{
    internal string Digest { get; } = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Bytes));

    internal static WorkingPng? Open(string path, BitmapSource? expected = null)
    {
        byte[] bytes;
        try { bytes = File.ReadAllBytes(path); }
        catch (FileNotFoundException) when (expected == null) { return null; }
        catch (DirectoryNotFoundException) when (expected == null) { return null; }
        return Decode(bytes, expected);
    }

    internal static WorkingPng Decode(byte[] bytes, BitmapSource? expected = null)
    {
        using var stream = new MemoryStream(bytes, false);
        var decoder = new PngBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var image = new FormatConvertedBitmap(decoder.Frames.Single(), PixelFormats.Bgr24, null, 0);
        image.Freeze();
        int width = image.PixelWidth, height = image.PixelHeight;
        if (expected != null && (width != expected.PixelWidth || height != expected.PixelHeight))
            throw new InvalidDataException();
        // Forcer le décodage complet, y compris à la reprise.
        int stride = checked(width * 3);
        var actual = new byte[checked(stride * height)];
        image.CopyPixels(actual, stride, 0);
        if (expected != null)
        {
            var original = new byte[actual.Length];
            expected.CopyPixels(original, stride, 0);
            if (!actual.AsSpan().SequenceEqual(original)) throw new InvalidDataException();
        }
        return new(bytes, image);
    }

    internal byte[] Thumbnail(Mark[] marks)
    {
        double scale = Math.Min(1, 320d / Math.Max(Image.PixelWidth, Image.PixelHeight));
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(Render(marks, scale)));
        using var buffer = new MemoryStream();
        encoder.Save(buffer);
        return buffer.ToArray();
    }

    // Une capture est opaque. Éliminer les arrondis alpha de WPF aux bords des glyphes.
    internal BitmapSource Render(Mark[] marks) =>
        new FormatConvertedBitmap(Render(marks, 1), PixelFormats.Bgr24, null, 0);

    BitmapSource Render(Mark[] marks, double scale)
    {
        var visual = new DrawingVisual();
        int w = Math.Max(1, (int)Math.Round(Image.PixelWidth * scale));
        int h = Math.Max(1, (int)Math.Round(Image.PixelHeight * scale));
        using (var d = visual.RenderOpen())
            d.DrawImage(Annotations.Compose(Image, marks), new Rect(0, 0, w, h));
        var bitmap = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        return bitmap;
    }

    internal static WorkingPng Protect(string path, BitmapSource original)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(original));
        // Ne pas exposer un PNG incomplet en cas de panne d’écriture.
        string pending = path + "." + Path.GetRandomFileName() + ".part";
        var file = new FileStream(pending, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (file)
            {
                encoder.Save(file);
                file.Flush(true);
            }
            // Même si un fichier apparaît pendant la sélection, aucun remplacement.
            File.Move(pending, path, overwrite: false);
        }
        catch
        {
            File.Delete(pending);
            throw;
        }
        return Open(path, original)!;
    }

    internal bool Unchanged(string path)
    {
        try { return File.ReadAllBytes(path).AsSpan().SequenceEqual(Bytes); }
        catch (Exception) { return false; }
    }

    internal void Discard(string path)
    {
        if (!Unchanged(path)) throw new InvalidDataException();
        File.Delete(path);
        if (Open(path) != null) throw new IOException();
    }
}
