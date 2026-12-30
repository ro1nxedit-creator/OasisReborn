#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Exchange;

internal class ExchangeCanceledResponse : IPacketHandler
{
    /// <inheritdoc />
    public ushort Opcode => 0x3088;

    /// <inheritdoc />
    public PacketDestination Destination => PacketDestination.Client;

    /// <inheritdoc />
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        session.Player.Exchange = null;

        Log.Notify("Exchange has been canceled.");

        EventManager.FireEvent("OnCancelExchange");
    }
}
