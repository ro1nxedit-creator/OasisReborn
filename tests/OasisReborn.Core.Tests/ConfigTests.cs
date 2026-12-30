using OasisReborn.Core;
using Xunit;

namespace OasisReborn.Core.Tests;

public class ConfigTests
{
    private enum SampleMode
    {
        First,
        Second,
    }

    private sealed class SampleConfig
    {
        public string Name { get; set; } = "default";

        public int Count { get; set; } = 3;

        public List<string> Items { get; set; } = new();

        public SampleMode Mode { get; set; } = SampleMode.Second;
    }

    private static string TempFile() =>
        Path.Combine(Path.GetTempPath(), "oasisreborn-tests", Guid.NewGuid().ToString("N"), "config.json");

    [Fact]
    public void Save_then_load_round_trips_the_data()
    {
        var path = TempFile();

        var config = new Config<SampleConfig>(path);
        config.Data.Name = "hello";
        config.Data.Count = 7;
        config.Data.Items.Add("a");
        config.Data.Mode = SampleMode.First;
        config.Save();

        var loaded = new Config<SampleConfig>(path);
        loaded.Load();

        Assert.Equal("hello", loaded.Data.Name);
        Assert.Equal(7, loaded.Data.Count);
        Assert.Equal(new[] { "a" }, loaded.Data.Items);
        Assert.Equal(SampleMode.First, loaded.Data.Mode);
        Assert.Contains("\"First\"", File.ReadAllText(path));
    }

    [Fact]
    public void Load_of_a_missing_file_keeps_the_defaults()
    {
        var path = TempFile();

        var config = new Config<SampleConfig>(path);
        config.Load();

        Assert.Equal("default", config.Data.Name);
        Assert.Equal(3, config.Data.Count);
        Assert.True(File.Exists(path));
    }
}
