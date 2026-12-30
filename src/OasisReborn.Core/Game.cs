#nullable disable
using OasisReborn.Core.Client;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Party;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.Core.Sessions;
using OasisReborn.FileSystem;

namespace OasisReborn.Core;

/// <summary>
///     Facade over the current <see cref="BotSession" />. The ported object layer
///     still reads the game state through these static members.
/// </summary>
public static class Game
{
    private static BotSession Session => SessionManager.Current;

    public static AcceptanceRequest AcceptanceRequest
    {
        get => Session.AcceptanceRequest;
        set => Session.AcceptanceRequest = value;
    }

    public static byte[] MacAddress
    {
        get => Session.MacAddress;
        set => Session.MacAddress = value;
    }

    public static ushort Port
    {
        get => Session.Port;
        set => Session.Port = value;
    }

    public static string JoinedServer
    {
        get => Session.JoinedServer;
        set => Session.JoinedServer = value;
    }

    public static IFileSystem MediaPk2
    {
        get => Session.MediaPk2;
        set => Session.MediaPk2 = value;
    }

    public static IFileSystem DataPk2
    {
        get => Session.DataPk2;
        set => Session.DataPk2 = value;
    }

    public static ReferenceManager ReferenceManager
    {
        get => Session.ReferenceManager;
        set => Session.ReferenceManager = value;
    }

    public static Player Player
    {
        get => Session.Player;
        internal set => Session.Player = value;
    }

    public static SpawnedBionic SelectedEntity
    {
        get => Session.SelectedEntity;
        set => Session.SelectedEntity = value;
    }

    internal static SpawnPacketInfo SpawnInfo
    {
        get => Session.SpawnInfo;
        set => Session.SpawnInfo = value;
    }

    internal static Packet ChunkedPacket
    {
        get => Session.ChunkedPacket;
        set => Session.ChunkedPacket = value;
    }

    public static Party Party
    {
        get => Session.Party;
        internal set => Session.Party = value;
    }

    public static bool Clientless
    {
        get => Session.Clientless;
        set => Session.Clientless = value;
    }

    public static bool Started
    {
        get => Session.Started;
        set => Session.Started = value;
    }

    public static bool Ready
    {
        get => Session.Ready;
        internal set => Session.Ready = value;
    }

    public static GameClientType ClientType
    {
        get => Session.ClientType;
        set => Session.ClientType = value;
    }

    public static PacketManager Packets => Session.Packets;

    public static Components.SpawnManager SpawnManager => Session.SpawnManager;

    public static Components.SkillManager SkillManager => Session.SkillManager;

    public static Components.ScriptManager ScriptManager => Session.ScriptManager;

    public static Components.ShoppingManager ShoppingManager => Session.ShoppingManager;

    public static Components.AlchemyManager AlchemyManager => Session.AlchemyManager;

    public static Components.PickupManager PickupManager => Session.PickupManager;

    public static Components.CommandManager CommandManager => Session.CommandManager;

    /// <summary>
    ///     Shows a notification in the game client using the notice chat type.
    /// </summary>
    public static void ShowNotification(string message) => Session.ShowNotification(message);

    /// <summary>
    ///     Starts the current session's proxy against the gateway of the configured division/server.
    /// </summary>
    public static void Start() => Session.Start();
}
