using System.Diagnostics;
using OasisReborn.Core.Components;

namespace OasisReborn.Core;

/// <summary>
/// Minimal logging facade. Replaced by Serilog when the host is wired up.
/// </summary>
public static class Log
{
    public static void Debug(object? message) => Write("debug", message);

    public static void Notify(object? message) => Write("info", message);

    public static void Warn(object? message) => Write("warn", message);

    public static void Error(object? message) => Write("error", message);

    public static void Status(object? message) => Write("status", message);

    public static void Fatal(Exception exception) => Write("fatal", exception);

    public static void NotifyLang(string key, params object[] args) => Notify(LanguageManager.GetLang(key, args));

    public static void WarnLang(string key, params object[] args) => Warn(LanguageManager.GetLang(key, args));

    public static void StatusLang(string key, params object[] args) => Status(LanguageManager.GetLang(key, args));

    public static void Append(LogLevel level, string message) => Write(level.ToString().ToLowerInvariant(), message);

    public static void AppendFormat(LogLevel level, string format, params object[] args) =>
        Append(level, string.Format(format, args));

    private static void Write(string level, object? message) => Trace.WriteLine($"[{level}] {message}");
}
