using System.Diagnostics;
using OasisReborn.Core.Components;

namespace OasisReborn.Core;

/// <summary>
/// Minimal logging facade. Replaced by Serilog when the host is wired up.
/// </summary>
public static class Log
{
    /// <summary>
    ///     Raised for every log line: (level, message). May be called from any thread.
    /// </summary>
    public static event Action<LogLevel, string>? MessageLogged;

    public static void Debug(object? message) => Write(LogLevel.Debug, message);

    public static void Notify(object? message) => Write(LogLevel.Notify, message);

    public static void Warn(object? message) => Write(LogLevel.Warning, message);

    public static void Error(object? message) => Write(LogLevel.Error, message);

    public static void Status(object? message) => Write(LogLevel.Notify, message);

    public static void Fatal(Exception exception) => Write(LogLevel.Fatal, exception);

    public static void NotifyLang(string key, params object[] args) => Notify(LanguageManager.GetLang(key, args));

    public static void WarnLang(string key, params object[] args) => Warn(LanguageManager.GetLang(key, args));

    public static void StatusLang(string key, params object[] args) => Status(LanguageManager.GetLang(key, args));

    public static void Append(LogLevel level, string message) => Write(level, message);

    public static void AppendFormat(LogLevel level, string format, params object[] args) =>
        Append(level, string.Format(format, args));

    private static void Write(LogLevel level, object? message)
    {
        var text = message?.ToString() ?? string.Empty;

        Trace.WriteLine($"[{level.ToString().ToLowerInvariant()}] {text}");
        MessageLogged?.Invoke(level, text);
    }
}
