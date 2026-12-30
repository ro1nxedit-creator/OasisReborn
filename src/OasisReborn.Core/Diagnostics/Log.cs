using System.Diagnostics;

namespace OasisReborn.Core.Diagnostics;

/// <summary>
/// Minimal logging facade. Replaced by Serilog when the host is wired up.
/// </summary>
public static class Log
{
    public static void Debug(string message) => Write("debug", message);

    public static void Notify(string message) => Write("info", message);

    public static void Warn(string message) => Write("warn", message);

    public static void Error(string message) => Write("error", message);

    private static void Write(string level, string message) => Trace.WriteLine($"[{level}] {message}");
}
