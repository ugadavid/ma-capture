using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MaCapture;

internal sealed class Journal
{
    static readonly Assembly Assembly = typeof(Journal).Assembly;
    internal static readonly string Version = Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
    static string Metadata(string key) => Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(x => x.Key == key).Value!;
    internal static readonly string Revision = Metadata("Sources"), Built = Metadata("UTC");
    internal readonly string DirectoryPath, Mode, WorkPath, DataPath;
    readonly Queue<string> buffer = new();
    static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement, UnicodeRanges.GeneralPunctuation) };
    readonly string session = DateTime.UtcNow.Ticks.ToString("x");
    int operation;
    internal bool Degraded { get; private set; }

    static int Limit(string key, int fallback, int max) =>
        int.TryParse(Environment.GetEnvironmentVariable("MC_LOG_" + key), out int n) ? Math.Clamp(n, 1, max) : fallback;
    readonly int days = Limit("DAYS", 14, 365), total = Limit("TOTAL_KB", 4096, 65536) * 1024;
    readonly int segment = Limit("FILE_KB", 256, 4096) * 1024;

    internal Journal(string profile, bool demo, string? testRoot = null)
    {
        if (!Regex.IsMatch(profile, @"\A[a-zA-Z0-9_-]{1,32}\z")) profile = "local";
        Mode = demo ? "Démonstration" : "Normal";
        var root = testRoot ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        DataPath = Path.Combine(root, "McSkys", "MaCapture", "profil-" + profile);
        WorkPath = Path.Combine(DataPath, "travail", "capture-en-cours.png");
        DirectoryPath = Path.Combine(root,
            "McSkys", "Logs", "MaCapture", "profil-" + profile, demo ? "demo" : "normal");
    }

    // Exclusivement des libellés techniques fixes et des compteurs. Aucune saisie.
    internal void Check(string action, string expected, string observed, bool ok, string last,
        long start, bool cancelled = false, Exception? cause = null, string component = "Atelier")
    {
        var utc = DateTime.UtcNow;
        var line = JsonSerializer.Serialize(new
        {
            utc,
            app = "Ma Capture",
            platform = "Windows",
            environment = "alpha",
            version = Version,
            revision = Revision,
            mode = Mode,
            session,
            operation = ++operation,
            component,
            action,
            step = "vérification",
            durationMs = Math.Round(Stopwatch.GetElapsedTime(start).TotalMilliseconds, 2),
            expected,
            observed,
            result = !ok ? "error" : cancelled ? "cancelled" : "success",
            severity = ok ? "info" : "error",
            lastConfirmed = last,
            code = cause?.HResult.ToString("X") ?? (ok ? null : "état inattendu"),
            cause = cause?.GetType().Name
        }, Json);
        try
        {
            Directory.CreateDirectory(DirectoryPath);
            long bytes = Encoding.UTF8.GetByteCount(line) + 1;
            var files = Segments().ToList();
            long volume = files.Sum(f => f.Length);
            foreach (var old in files.ToArray())
            {
                if (old.LastWriteTimeUtc >= utc.AddDays(-days) && volume + bytes <= total) break;
                volume -= old.Length;
                old.Delete();
                files.Remove(old);
            }
            var lastFile = files.LastOrDefault();
            var prefix = $"mc-{utc:yyyyMMdd}-";
            var path = lastFile != null && lastFile.Name.StartsWith(prefix) && lastFile.Length + bytes <= Math.Min(total, segment)
                ? lastFile.FullName : Path.Combine(DirectoryPath, $"{prefix}{utc.Ticks}.jsonl");
            if (bytes > Math.Min(total, segment)) throw new IOException();
            File.AppendAllText(path, line + "\n", new UTF8Encoding(false));
        }
        catch (Exception)
        {
            Degraded = true;
            buffer.Enqueue(line);
            if (buffer.Count > 256) buffer.Dequeue();
        }
    }

    IEnumerable<FileInfo> Segments() => new DirectoryInfo(DirectoryPath).EnumerateFiles("mc-*.jsonl")
        .Where(f => Regex.IsMatch(f.Name, @"^mc-\d{8}-\d+\.jsonl$")).OrderBy(f => f.LastWriteTimeUtc);

    internal string Read(DateTime? until = null)
    {
        var events = new List<(DateTime time, string line)>();
        void Add(string line)
        {
            try
            {
                using var doc = JsonDocument.Parse(line);
                var time = doc.RootElement.GetProperty("utc").GetDateTime();
                if (until == null || time >= until.Value.AddMinutes(-2) && time <= until.Value)
                    events.Add((time, line));
            }
            catch (Exception) { Degraded = true; }
        }
        try
        {
            foreach (var f in Segments())
                foreach (var line in File.ReadLines(f.FullName)) Add(line);
        }
        catch (Exception) { Degraded = true; }
        foreach (var line in buffer) Add(line);
        return string.Join(Environment.NewLine, events.OrderByDescending(x => x.time).Select(x => x.line));
    }
}
