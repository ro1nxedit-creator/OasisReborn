#nullable disable
namespace OasisReborn.Core;

/// <summary>
///     TEMPORARY shim for the old static Kernel that the ported object layer still reads.
/// </summary>
public static class Kernel
{
    public static int TickCount => Environment.TickCount & int.MaxValue;

    public static string BasePath => AppContext.BaseDirectory;

    public static bool EnableCollisionDetection { get; set; } = true;

    public static BotControl Bot { get; } = new();

    public static Network.Proxy Proxy { get; set; }
}

public sealed class BotControl
{
    public bool Running { get; set; }

    public void Start() => Running = true;

    public void Stop() => Running = false;
}
