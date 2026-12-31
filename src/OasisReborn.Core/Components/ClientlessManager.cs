#nullable disable warnings
using System.Threading;
using System.Threading.Tasks;
using OasisReborn.Core.Event;
using OasisReborn.Core.Network;

namespace OasisReborn.Core.Components;

/// <summary>
///     Clientless mode: the proxy talks to the servers without a game client.
///     Ported from RSBot.Core.Components.ClientlessManager (the VTC branch was dropped).
/// </summary>
public class ClientlessManager
{
    /// <summary>The session this manager works on.</summary>
    public static Sessions.BotSession Session { get; set; }

    private static int _keepAliveGeneration;

    /// <summary>
    ///     Optional regional authentication handler provided by the host plugin.
    ///     Returns <c>true</c> if authentication succeeded (or is not required).
    /// </summary>
    public static Func<Task<bool>> RegionalAuthHandler { get; set; }

    /// <summary>
    ///     Runs the regional auth flow if a handler is registered.
    /// </summary>
    public static async Task<bool> HandleRegionalAuth()
    {
        if (RegionalAuthHandler != null)
            return await RegionalAuthHandler();

        return true;
    }

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    public static void Initialize()
    {
        Session = Sessions.SessionManager.Current;

        EventManager.SubscribeEvent("OnAgentServerDisconnected", OnAgentServerDisconnected);
        EventManager.SubscribeEvent("OnAgentServerConnected", OnAgentServerConnected);
    }

    /// <summary>
    ///     Kills the client.
    /// </summary>
    public static void GoClientless()
    {
        TryGoClientless();
    }

    public static bool TryGoClientless()
    {
        if (Session.Clientless)
            return true;

        if (Kernel.Proxy == null)
            return false;

        Kernel.Proxy.Client?.Shutdown();
        Session.Clientless = true;

        KeepAlivePacketWorker();
        return true;
    }

    /// <summary>
    ///     Requests the server list.
    /// </summary>
    public static void RequestServerList()
    {
        if (Kernel.Proxy == null || !Kernel.Proxy.IsConnectedToGatewayserver)
            return;

        Session.Packets.SendPacket(new Packet(0x6101, true), PacketDestination.Server);
    }

    /// <summary>
    ///     Called when [agent server disconnected].
    /// </summary>
    private static async void OnAgentServerDisconnected()
    {
        if (!Session.Clientless)
            return;

        var delay = 10000;
        if (GlobalConfig.Profile.Bot.EnableWaitAfterDC)
            delay = (int)GlobalConfig.Profile.Bot.WaitAfterDC * 60 * 1000;

        Log.Warn($"Attempting relogin in {delay / 1000} seconds...");
        await Task.Delay(delay);

        var userAuthenticated = await HandleRegionalAuth();
        if (!userAuthenticated)
        {
            Log.Warn("Regional auth failed!");
            return;
        }

        Session.Start();
    }

    /// <summary>
    ///     Called when [agent server connected].
    /// </summary>
    private static void OnAgentServerConnected()
    {
        if (!Session.Clientless)
            return;

        KeepAlivePacketWorker();
    }

    /// <summary>
    ///     Pings the server.
    /// </summary>
    private static async void KeepAlivePacketWorker()
    {
        var proxy = Kernel.Proxy;
        var generation = Interlocked.Increment(ref _keepAliveGeneration);
        while (
            ReferenceEquals(Kernel.Proxy, proxy)
            && proxy != null
            && Session.Clientless
            && proxy.IsConnectedToAgentserver
            && generation == Volatile.Read(ref _keepAliveGeneration)
        )
        {
            await Task.Delay(10000);
            if (
                !ReferenceEquals(Kernel.Proxy, proxy)
                || !Session.Clientless
                || !proxy.IsConnectedToAgentserver
                || generation != Volatile.Read(ref _keepAliveGeneration)
            )
                return;

            Session.Packets.SendPacket(new Packet(0x2002), PacketDestination.Server);
        }
    }
}
