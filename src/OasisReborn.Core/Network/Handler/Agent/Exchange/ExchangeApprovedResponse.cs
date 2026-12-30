#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Exchange;

internal class ExchangeApprovedResponse : IPacketHandler
{
    /// <inheritdoc />
    public ushort Opcode => 0x3087;

    /// <inheritdoc />
    public PacketDestination Destination => PacketDestination.Client;

    /// <inheritdoc />
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        session.Player.Exchange.Complete();
        session.Player.Exchange = null;

        Log.Notify("Exchange completed.");

        EventManager.FireEvent("OnApproveExchange");
    }
}
