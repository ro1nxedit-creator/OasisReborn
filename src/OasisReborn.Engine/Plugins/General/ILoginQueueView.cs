#nullable disable warnings
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.General;

/// <summary>
///     The login-queue window the gateway pending responses drive; the Avalonia view implements it.
/// </summary>
public interface ILoginQueueView
{
    void Start(int count, int timestamp);

    void Update(Packet packet);

    void End();
}

/// <summary>
///     Holds the views the General plugin writes to.
/// </summary>
public static class GeneralViewSink
{
    public static ILoginQueueView PendingWindow { get; set; }
}
