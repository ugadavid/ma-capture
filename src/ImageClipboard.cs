using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media.Imaging;

namespace MaCapture;

static class ImageClipboard
{
    const uint Dib = 8;
    [DllImport("user32")] static extern bool OpenClipboard(nint owner);
    [DllImport("user32")] static extern bool CloseClipboard();
    [DllImport("user32")] static extern bool EmptyClipboard();
    [DllImport("user32")] static extern nint GetClipboardOwner();
    [DllImport("user32")] static extern nint SetClipboardData(uint format, nint memory);
    [DllImport("user32")] static extern nint GetClipboardData(uint format);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern uint RegisterClipboardFormat(string name);
    [DllImport("kernel32")] static extern nint GlobalAlloc(uint flags, nuint bytes);
    [DllImport("kernel32")] static extern nint GlobalLock(nint memory);
    [DllImport("kernel32")] static extern bool GlobalUnlock(nint memory);
    [DllImport("kernel32")] static extern nint GlobalFree(nint memory);
    [DllImport("kernel32")] static extern nuint GlobalSize(nint memory);

    static void Publish(uint format, byte[] bytes)
    {
        nint memory = GlobalAlloc(2, (nuint)bytes.Length); // GMEM_MOVEABLE
        if (memory == 0) throw new OutOfMemoryException();
        try
        {
            nint data = GlobalLock(memory);
            if (data == 0) throw new IOException();
            try { Marshal.Copy(bytes, 0, data, bytes.Length); }
            finally { GlobalUnlock(memory); }
            if (SetClipboardData(format, memory) == 0) throw new IOException();
            memory = 0; // Désormais à Windows.
        }
        finally { if (memory != 0) GlobalFree(memory); }
    }

    internal static void Put(nint owner, BitmapSource image)
    {
        // CF_DIB = BMP sans les 14 octets du BITMAPFILEHEADER. BGR opaque pour Paint.
        var encoder = new BmpBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(image, PixelFormats.Bgr24, null, 0)));
        using var buffer = new MemoryStream();
        encoder.Save(buffer);
        var dib = buffer.GetBuffer().AsSpan(14, checked((int)buffer.Length - 14)).ToArray();
        uint localOnly = RegisterClipboardFormat("ExcludeClipboardContentFromMonitorProcessing");
        if (owner == 0 || localOnly == 0 || !OpenClipboard(owner)) throw new IOException();
        try
        {
            if (!EmptyClipboard()) throw new IOException();
            Publish(localOnly, new byte[4]);
            Publish(Dib, dib);
            // Aucune réouverture, aucune lecture si la publication ou la propriété a échoué.
            if (GetClipboardOwner() != owner) throw new IOException();
            nint memory = GetClipboardData(Dib);
            if (memory == 0 || GlobalSize(memory) < (nuint)dib.Length) throw new InvalidDataException();
            var actual = new byte[dib.Length];
            nint data = GlobalLock(memory);
            if (data == 0) throw new IOException();
            try { Marshal.Copy(data, actual, 0, actual.Length); }
            finally { GlobalUnlock(memory); }
            if (!actual.AsSpan().SequenceEqual(dib)) throw new InvalidDataException();
        }
        finally { if (!CloseClipboard()) throw new IOException(); }
    }
}
