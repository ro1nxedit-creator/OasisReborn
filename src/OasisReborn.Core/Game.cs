#nullable disable
using OasisReborn.Core.Client;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Party;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.FileSystem;

namespace OasisReborn.Core;

/// <summary>
///     State shared by the ported object layer (the old static Game).
///     TEMPORARY: one <c>BotSession</c> instance per account replaces this.
/// </summary>
public static class Game
{
    public static AcceptanceRequest AcceptanceRequest;

    public static byte[] MacAddress { get; set; }

    public static ushort Port { get; set; }

    public static string JoinedServer { get; set; }

    public static IFileSystem MediaPk2 { get; set; }

    public static IFileSystem DataPk2 { get; set; }

    public static ReferenceManager ReferenceManager { get; set; }

    public static Player Player { get; internal set; }

    public static SpawnedBionic SelectedEntity { get; set; }

    internal static SpawnPacketInfo SpawnInfo { get; set; }

    internal static Packet ChunkedPacket { get; set; }

    public static Party Party { get; internal set; }

    public static bool Clientless { get; set; }

    public static bool Started { get; set; }

    public static bool Ready { get; internal set; }

    public static GameClientType ClientType { get; set; }

    public static PacketManager Packets { get; set; }
}
