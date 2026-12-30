#nullable disable
using System.IO;
using System.Threading;
using OasisReborn.Core.Agent;

namespace OasisReborn.Core.Network;

/// <summary>
///     One session's connection: it listens for the game client, connects to the gateway and then to the
///     agent server, and routes every packet through the session's <see cref="PacketManager" />.
///     Rewritten from OasisBot's Proxy: no static Kernel/Game state, one instance per account.
/// </summary>
public sealed class Proxy : IDisposable
{
    private enum ConnectionTarget
    {
        None = 0,
        Gateway = 1,
        Agent = 2,
    }

    private readonly object _gate = new();
    private readonly PacketManager _packets;
    private CancellationTokenSource _agentHandoffCancellation;
    private volatile bool _shutdown;

    private ConnectionTarget _connectionTarget;
    private string _gatewayIp;
    private ushort _gatewayPort;
    private string _agentIp;
    private ushort _agentPort;

    // Avoid log spam when the remote end drops quickly or connection attempts fail repeatedly.
    private DateTime _lastGatewayDisconnectLogUtc;
    private DateTime _lastAgentDisconnectLogUtc;

    private AgentClient _agent;

    public Proxy(PacketManager packets)
    {
        _packets = packets ?? throw new ArgumentNullException(nameof(packets));
        _packets.Send = SendTo;
    }

    /// <summary>
    ///     When true no game client is expected: the proxy connects to the gateway by itself.
    /// </summary>
    public bool Clientless { get; set; }

    public bool IsClientConnected { get; private set; }

    /// <summary>
    ///     The session token the gateway hands out at login and the client must echo.
    /// </summary>
    public uint Token { get; set; }

    public ushort Port { get; private set; }

    public Client Client { get; private set; }

    public Server Server { get; private set; }

    public bool IsConnectedToGatewayserver { get; private set; }

    public bool IsConnectedToAgentserver { get; private set; }

    /// <summary>
    ///     True while the gateway connection is being handed over to the agent server.
    /// </summary>
    public bool IsSwitchingToAgentserver { get; private set; }

    /// <summary>
    ///     The agent running inside the game client, when one is attached.
    /// </summary>
    public AgentClient Agent => _agent;

    public event Action ClientConnected;

    public event Action ClientDisconnected;

    public event Action<Packet> ClientPacketReceived;

    public event Action<Packet> ServerPacketReceived;

    public event Action GatewayConnected;

    public event Action GatewayDisconnected;

    public event Action AgentConnected;

    public event Action AgentDisconnected;

    /// <summary>
    ///     Starts listening for the game client (unless <see cref="Clientless" />) and connects to the gateway.
    /// </summary>
    public void Start(ushort clientPort, string gatewayIp, ushort gatewayPort)
    {
        if (_shutdown)
            throw new InvalidOperationException("This proxy has been shut down.");

        Port = clientPort;
        _gatewayIp = gatewayIp;
        _gatewayPort = gatewayPort;

        if (!Clientless)
        {
            CreateNewClientInstance(clientPort);
            Port = Client.BoundPort;
        }
        else
        {
            ConnectToGatewayserver();
        }
    }

    /// <summary>
    ///     Stops the client listener and the server connection and raises the matching disconnected event.
    /// </summary>
    /// <summary>
    ///     Connects to the agent injected into the client process and checks that it answers.
    /// </summary>
    public bool AttachAgent(int processId)
    {
        DetachAgent();

        try
        {
            var agent = new AgentClient(processId);

            if (!agent.Ping())
            {
                agent.Dispose();
                Log.Warn($"[Proxy] The agent in process {processId} did not answer the ping.");
                return false;
            }

            _agent = agent;
            Log.Debug($"[Proxy] Connected to the agent in process {processId}.");
            return true;
        }
        catch (Exception ex)
        {
            Log.Error($"[Proxy] Could not connect to the agent in process {processId}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    ///     Disconnects from the agent (the agent itself stays in the client).
    /// </summary>
    public void DetachAgent()
    {
        var agent = Interlocked.Exchange(ref _agent, null);
        agent?.Dispose();
    }

    public void Shutdown()
    {
        Client client;
        Server server;
        ConnectionTarget disconnectedFrom;

        lock (_gate)
        {
            if (_shutdown)
                return;

            disconnectedFrom =
                IsConnectedToAgentserver ? ConnectionTarget.Agent
                : IsConnectedToGatewayserver ? ConnectionTarget.Gateway
                : _connectionTarget;

            _shutdown = true;
            CancelAgentHandoffLocked();
            _connectionTarget = ConnectionTarget.None;
            IsConnectedToGatewayserver = false;
            IsConnectedToAgentserver = false;
            IsSwitchingToAgentserver = false;
            IsClientConnected = false;

            client = Client;
            Client = null;
            server = Server;
            Server = null;
        }

        client?.Shutdown();
        server?.Disconnect();
        DetachAgent();

        _agentIp = null;
        _agentPort = 0;
        _gatewayIp = null;
        _gatewayPort = 0;

        if (disconnectedFrom == ConnectionTarget.Agent)
        {
            Log.Warn("Disconnected from game server!");
            AgentDisconnected?.Invoke();
        }
        else if (disconnectedFrom == ConnectionTarget.Gateway)
        {
            Log.Debug("Disconnected from login server!");
            GatewayDisconnected?.Invoke();
        }
    }

    public void Dispose() => Shutdown();

    /// <summary>
    ///     Switches to the agent server once the gateway has announced its address.
    /// </summary>
    public void SetAgentserverAddress(string ip, ushort port)
    {
        using var handoff = new CancellationTokenSource();
        if (TryBeginAgentHandoff(ip, port, handoff))
            TryCompleteAgentHandoff(handoff);
    }

    /// <summary>
    ///     Starts the gateway -> agent switch. The gateway connection is expected to drop during it.
    /// </summary>
    public bool TryBeginAgentHandoff(string ip, ushort port, CancellationTokenSource handoff)
    {
        lock (_gate)
        {
            if (_shutdown)
                return false;

            CancelAgentHandoffLocked();
            _agentHandoffCancellation = handoff;
            _agentIp = ip;
            _agentPort = port;
            IsSwitchingToAgentserver = true;
            return true;
        }
    }

    /// <summary>
    ///     Finishes the switch: replaces the gateway connection with a connection to the agent server.
    /// </summary>
    public bool TryCompleteAgentHandoff(CancellationTokenSource handoff)
    {
        lock (_gate)
        {
            if (_shutdown || handoff.IsCancellationRequested || !ReferenceEquals(_agentHandoffCancellation, handoff))
                return false;

            _agentHandoffCancellation = null;
            ConnectToAgentserver();
            return true;
        }
    }

    public void EndAgentHandoff(CancellationTokenSource handoff)
    {
        lock (_gate)
        {
            if (ReferenceEquals(_agentHandoffCancellation, handoff))
                _agentHandoffCancellation = null;
        }
    }

    private void CancelAgentHandoffLocked()
    {
        var handoff = _agentHandoffCancellation;
        _agentHandoffCancellation = null;
        handoff?.Cancel();
    }

    private void ConnectToGatewayserver()
    {
        Log.Notify($"Connecting to gateway server [{_gatewayIp}:{_gatewayPort}]...");

        CreateNewServerInstance();

        _connectionTarget = ConnectionTarget.Gateway;

        Server.Connect(_gatewayIp, _gatewayPort);
    }

    private void ConnectToAgentserver()
    {
        Log.Notify($"Connecting to agent server [{_agentIp}:{_agentPort}]...");

        CreateNewServerInstance();

        _connectionTarget = ConnectionTarget.Agent;

        Server.Connect(_agentIp, _agentPort);
    }

    private void CreateNewServerInstance()
    {
        // We switch between gateway and agent by replacing the Server instance.
        // Detach handlers before disconnecting the old server; otherwise its delayed disconnect
        // can be misclassified as the new connection target and trigger relogin.
        var oldServer = Server;
        if (oldServer != null)
        {
            oldServer.Connected -= OnServerConnected;
            oldServer.Disconnected -= OnServerDisconnected;
            oldServer.PacketReceived -= OnServerPacketReceived;

            if (oldServer.IsConnected)
                oldServer.Disconnect();
        }

        IsConnectedToGatewayserver = false;
        IsConnectedToAgentserver = false;
        _connectionTarget = ConnectionTarget.None;

        Server = new Server();
        Server.Connected += OnServerConnected;
        Server.Disconnected += OnServerDisconnected;
        Server.PacketReceived += OnServerPacketReceived;
    }

    private void CreateNewClientInstance(ushort clientPort)
    {
        Client = new Client();
        Client.Connected += OnClientConnected;
        Client.PacketReceived += OnClientPacketReceived;
        Client.Disconnected += OnClientDisconnected;
        Client.Listen(clientPort);
    }

    /// <summary>
    ///     Routes one received packet: hooks, forwarding, handlers, callbacks.
    /// </summary>
    private void HandleReceivedPacket(Packet packet, PacketDestination destination)
    {
        if (_shutdown)
            return;

        try
        {
            packet = _packets.CallHook(packet, destination);
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
        }

        if (packet == null || _shutdown)
            return;

        try
        {
            _packets.SendPacket(packet, destination);

            packet.SeekRead(0, SeekOrigin.Begin);

            _packets.CallHandler(packet, destination);
            _packets.CallCallback(packet);
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
        }
    }

    /// <summary>
    ///     Sends a packet out through the client or the server socket. Used by <see cref="PacketManager.Send" />.
    /// </summary>
    private void SendTo(Packet packet, PacketDestination destination)
    {
        switch (destination)
        {
            case PacketDestination.Client:
                if (!Clientless)
                    Client?.Send(packet);
                break;

            case PacketDestination.Server:
                Server?.Send(packet);
                break;
        }
    }

    private void OnClientConnected()
    {
        Log.Notify("A new silkroad client connected.");

        IsClientConnected = true;

        ClientConnected?.Invoke();

        if (!IsConnectedToGatewayserver && !IsConnectedToAgentserver)
            ConnectToGatewayserver();
    }

    private void OnClientDisconnected()
    {
        IsClientConnected = false;

        ClientDisconnected?.Invoke();
    }

    private void OnClientPacketReceived(Packet packet)
    {
        if (_shutdown || Clientless)
            return;

        HandleReceivedPacket(packet, PacketDestination.Server);

        if (!_shutdown && !Clientless)
            ClientPacketReceived?.Invoke(packet);
    }

    private void OnServerPacketReceived(Packet packet)
    {
        HandleReceivedPacket(packet, PacketDestination.Client);

        ServerPacketReceived?.Invoke(packet);
    }

    private void OnServerConnected()
    {
        if (_connectionTarget == ConnectionTarget.Gateway)
        {
            IsConnectedToGatewayserver = true;
            IsConnectedToAgentserver = false;
            GatewayConnected?.Invoke();
        }
        else if (_connectionTarget == ConnectionTarget.Agent)
        {
            IsConnectedToGatewayserver = false;
            IsConnectedToAgentserver = true;
            IsSwitchingToAgentserver = false;
            AgentConnected?.Invoke();
        }
    }

    private void OnServerDisconnected()
    {
        ConnectionTarget disconnectedFrom;
        bool writeLog;

        lock (_gate)
        {
            if (_shutdown)
                return;

            disconnectedFrom =
                IsConnectedToAgentserver ? ConnectionTarget.Agent
                : IsConnectedToGatewayserver ? ConnectionTarget.Gateway
                : _connectionTarget;

            if (disconnectedFrom == ConnectionTarget.None)
                return;

            var wasConnected =
                disconnectedFrom == ConnectionTarget.Agent ? IsConnectedToAgentserver : IsConnectedToGatewayserver;

            _connectionTarget = ConnectionTarget.None;
            IsConnectedToAgentserver = false;
            IsConnectedToGatewayserver = false;

            if (disconnectedFrom == ConnectionTarget.Gateway && IsSwitchingToAgentserver)
                return;

            IsSwitchingToAgentserver = false;

            var now = DateTime.UtcNow;
            var lastLog =
                disconnectedFrom == ConnectionTarget.Agent ? _lastAgentDisconnectLogUtc : _lastGatewayDisconnectLogUtc;

            writeLog = wasConnected || (now - lastLog).TotalSeconds >= 3;
            if (writeLog)
            {
                if (disconnectedFrom == ConnectionTarget.Agent)
                    _lastAgentDisconnectLogUtc = now;
                else
                    _lastGatewayDisconnectLogUtc = now;
            }
        }

        if (writeLog)
        {
            if (disconnectedFrom == ConnectionTarget.Agent)
                Log.Warn("Disconnected from game server!");
            else
                Log.Debug("Disconnected from login server!");
        }

        if (disconnectedFrom == ConnectionTarget.Agent)
            AgentDisconnected?.Invoke();
        else
            GatewayDisconnected?.Invoke();
    }
}
