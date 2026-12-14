using System.Text.Json;

namespace SimpleSticky.Core;

/// <summary>
/// Tiny local JSON store. Writes are atomic (temp file + replace) so a crash
/// mid-save cannot destroy the user's stickies.
/// </summary>
public sealed class JsonStore<T> where T : class, new()
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly object _gate = new();

    public JsonStore(string filePath) => FilePath = filePath;

    public string FilePath { get; }
    public bool Exists => File.Exists(FilePath);

    public T Load()
    {
        lock (_gate)
        {
            if (!File.Exists(FilePath))
                return new T();

            try
            {
                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<T>(json, Options) ?? new T();
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                // Never silently throw away a corrupt file: keep it for recovery.
                try
                {
                    var backup = FilePath + ".corrupt-" +
                                 DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".bak";
                    File.Copy(FilePath, backup, overwrite: false);
                }
                catch
                {
                    // Best effort only; starting with empty data is still better than crashing.
                }
                return new T();
            }
        }
    }

    public void Save(T value)
    {
        lock (_gate)
        {
            var directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(value, Options));
            File.Move(tempPath, FilePath, overwrite: true);
        }
    }
}
