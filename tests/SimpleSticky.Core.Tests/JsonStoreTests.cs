using SimpleSticky.Core;
using Xunit;

namespace SimpleSticky.Core.Tests;

public class JsonStoreTests : IDisposable
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), "simple-sticky-tests-" + Guid.NewGuid());

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public void RoundTripsNotesAndSettings()
    {
        var store = new JsonStore<AppData>(Path.Combine(_directory, "data.json"));
        var data = new AppData();
        data.Notes.Add(new StickyNote { Text = "Hallo https://example.com" });
        store.Save(data);

        var loaded = store.Load();
        var note = Assert.Single(loaded.Notes);
        Assert.Equal("Hallo https://example.com", note.Text);
        Assert.Equal("Ctrl + Alt + N", loaded.Settings.Hotkey.Display);
    }

    [Fact]
    public void MissingFileReturnsDefaults()
    {
        var store = new JsonStore<AppData>(Path.Combine(_directory, "nope.json"));
        Assert.Empty(store.Load().Notes);
        Assert.False(store.Exists);
    }

    [Fact]
    public void CorruptFileIsBackedUpAndDefaultsReturned()
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, "data.json");
        File.WriteAllText(path, "{ this is not json");

        var store = new JsonStore<AppData>(path);
        Assert.Empty(store.Load().Notes);
        Assert.NotEmpty(Directory.GetFiles(_directory, "*.bak"));
    }
}
