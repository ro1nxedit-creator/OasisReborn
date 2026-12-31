#nullable disable
using System.Diagnostics;
using System.IO;

namespace OasisReborn.Core.Components;

using LangDict = Dictionary<string, string>;

/// <summary>
///     Language strings per assembly (Data/Languages/&lt;assembly&gt;/&lt;language&gt;.rsl).
///     Ported from RSBot.Core.Components.LanguageManager without the WinForms translation helpers.
/// </summary>
public class LanguageManager
{
    private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "Data", "Languages");

    private static readonly Dictionary<string, LangDict> _values = new();

    /// <summary>
    ///     Parse the language file.
    /// </summary>
    public static LangDict ParseLanguageFile(string file)
    {
        var languages = new LangDict();
        var lines = File.ReadAllLines(file);

        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            if (string.IsNullOrEmpty(trimmedLine) || !trimmedLine.Contains("="))
                continue;

            var parts = trimmedLine.Split(new[] { '=' }, 2);
            if (parts.Length < 2)
                continue;

            var key = parts[0].Trim();
            var value = parts[1].Trim().Trim('"');

            value = value.Replace("\\r\\n", "\r\n").Replace("\\n", "\n").Replace("\\r", "\r");

            if (!languages.ContainsKey(key))
                languages[key] = value;
        }

        return languages;
    }

    /// <summary>
    ///     Load the language file of the given assembly.
    /// </summary>
    public static void Load(string assembly, string language = "en_US")
    {
        var path = Path.Combine(_path, assembly, language + ".rsl");
        if (!File.Exists(path))
            return;

        _values[assembly] = ParseLanguageFile(path);
    }

    /// <summary>
    ///     Loads every language file of the given language:
    ///     Data/Languages/&lt;assembly&gt;/&lt;language&gt;.rsl for each folder.
    /// </summary>
    public static void LoadAll(string language = "en_US")
    {
        if (!Directory.Exists(_path))
            return;

        foreach (var directory in Directory.GetDirectories(_path))
            Load(Path.GetFileName(directory), language);
    }

    /// <summary>
    ///     Get language value for the calling assembly.
    /// </summary>
    public static string GetLang(string key)
    {
        var trace = new StackTrace();

        var parent = string.Empty;
        for (var i = 0; i < trace.FrameCount; i++)
        {
            parent = Path.GetFileNameWithoutExtension(trace.GetFrame(i).GetMethod().Module.Name);
            if (parent != "OasisReborn.Core")
                break;
        }

        if (_values.ContainsKey(parent) && _values[parent].ContainsKey(key))
            return _values[parent][key];

        return string.Empty;
    }

    public static string GetLang(string key, params object[] args)
    {
        return string.Format(GetLang(key), args);
    }

    public static string GetLangBySpecificKey(string parent, string key, string @default = "")
    {
        if (_values.ContainsKey(parent) && _values[parent].ContainsKey(key))
            return _values[parent][key];

        return @default;
    }
}
