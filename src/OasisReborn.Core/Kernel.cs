#nullable disable
namespace OasisReborn.Core;

/// <summary>
///     TEMPORARY shim for the old static Kernel that the ported object layer still reads.
/// </summary>
public static class Kernel
{
    public static int TickCount => Environment.TickCount & int.MaxValue;

    public static bool EnableCollisionDetection { get; set; } = true;

    public static BotControl Bot { get; } = new();
}

public sealed class BotControl
{
    public bool Running { get; set; }

    public void Stop() => Running = false;
}
