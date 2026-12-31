#nullable disable
using OasisReborn.Core.Client;
using OasisReborn.Core.Components;
using OasisReborn.Core.Extensions;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Party;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.FileSystem;

namespace OasisReborn.Core.Sessions;

/// <summary>
///     One account session: its game state, its packet manager and its proxy.
///     This replaces the old static <c>Game</c>; one instance per account tab.
/// </summary>
public sealed class BotSession
{
    public string Name { get; set; } = "Default";

    public GameClientType ClientType
    {
        get => ClientVersion.ClientType;
        set => ClientVersion.ClientType = value;
    }

    public SessionState State { get; set; } = SessionState.Stopped;

    public Player Player { get; internal set; }

    public Party Party { get; internal set; }

    public SpawnedBionic SelectedEntity { get; set; }

    public AcceptanceRequest AcceptanceRequest;

    public bool Clientless { get; set; }

    public bool Started { get; set; }

    public bool Ready { get; internal set; }

    public ushort Port { get; set; }

    public string JoinedServer { get; set; }

    public byte[] MacAddress { get; set; }

    public IFileSystem MediaPk2 { get; set; }

    public IFileSystem DataPk2 { get; set; }

    public ReferenceManager ReferenceManager { get; set; }

    public PacketManager Packets { get; } = new();

    public BotSession()
    {
        Packets.Session = this;

        SpawnManager.Session = this;
        SkillManager.Session = this;
        ShoppingManager.Session = this;
        ScriptManager.Session = this;
        AlchemyManager.Session = this;
        PickupManager.Session = this;
        CommandManager.Session = this;
    }

    public SpawnManager SpawnManager { get; } = new();

    public SkillManager SkillManager { get; } = new();

    public ScriptManager ScriptManager { get; } = new();

    public ShoppingManager ShoppingManager { get; } = new();

    public AlchemyManager AlchemyManager { get; } = new();

    public PickupManager PickupManager { get; } = new();

    public CommandManager CommandManager { get; } = new();

    public Proxy Proxy { get; set; }

    internal SpawnPacketInfo SpawnInfo { get; set; }

    internal Packet ChunkedPacket { get; set; }

    /// <summary>
    ///     Shows a notification in the game client using the notice chat type.
    /// </summary>
    public void ShowNotification(string message)
    {
        if (!Ready)
            return;

        var chatPacket = new Packet(0x3026);
        chatPacket.WriteByte(ChatType.Notice);
        chatPacket.WriteConditonalString(message);

        Packets.SendPacket(chatPacket, PacketDestination.Client);
    }

    /// <summary>
    ///     Starts the session proxy against the gateway of the configured division/server.
    /// </summary>
    public void Start()
    {
        Started = false;

        if (Kernel.Bot.Running)
            Kernel.Bot.Stop();

        Proxy?.Shutdown();

        if (ReferenceManager == null)
            throw new InvalidOperationException(
                "The game data is not loaded: set the Silkroad directory in the Settings page and try again."
            );

        var divisionIndex = GlobalConfig.Profile.DivisionIndex;
        var serverIndex = GlobalConfig.Profile.GatewayIndex;

        Port = 0;

        Proxy = new Proxy(Packets);

        Started = true;
        try
        {
            Proxy.Start(
                Port,
                ReferenceManager.DivisionInfo.Divisions[divisionIndex].GatewayServers[serverIndex],
                ReferenceManager.GatewayInfo.Port
            );
            Port = Proxy.Port;
        }
        catch
        {
            Proxy.Shutdown();
            throw;
        }
    }
}
