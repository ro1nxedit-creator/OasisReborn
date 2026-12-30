#nullable disable warnings
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OasisReborn.Core;

/// <summary>
///     A JSON-backed settings file. Replaces OasisBot's Newtonsoft-based Config&lt;T&gt; with System.Text.Json.
/// </summary>
public class Config<T>
    where T : class, new()
{
    private readonly ConcurrentDictionary<string, string> _config;

    private readonly string _path;

    public T Data { get; set; } = new();

    private static readonly JsonSerializerOptions _jsonSettings = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public Config(string file)
    {
        _path = file;

        CheckPath();
    }

    /// <summary>
    ///     Loads the specified file.
    /// </summary>
    public void Load()
    {
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);
        if (!File.Exists(_path))
        {
            Data = new T();
            Save();
            return;
        }
        try
        {
            var json = File.ReadAllText(_path);
            Data = JsonSerializer.Deserialize<T>(json, _jsonSettings) ?? new T();
        }
        catch (Exception ex)
        {
            Log.Debug($"[Config] Error loading config from '{_path}': {ex.Message}");
            Data = new T();
        }
    }

    /// <summary>
    ///     Saves the specified file.
    /// </summary>
    public void Save()
    {
        try
        {
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            var json = JsonSerializer.Serialize(Data, _jsonSettings);
            File.WriteAllText(_path, json);
        }
        catch (Exception ex)
        {
            Log.Debug($"[Config] Error saving config to '{_path}': {ex.Message}");
        }
    }

    /// <summary>
    ///     Check directories
    /// </summary>
    private void CheckPath()
    {
        var directory = Path.GetDirectoryName(_path);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        if (!File.Exists(_path))
            File.Create(_path).Dispose();
    }
}
