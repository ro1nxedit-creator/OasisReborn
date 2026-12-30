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

    public static Bot Bot { get; set; } = new();

    public static string Language { get; set; } = "en_US";

    public static Network.Proxy Proxy
    {
        get => Sessions.SessionManager.Current.Proxy;
        set => Sessions.SessionManager.Current.Proxy = value;
    }
}
