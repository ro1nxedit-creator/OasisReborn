#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Exchange;

internal class ExchangeUpdateItemsResponse : IPacketHandler
{
    /// <inheritdoc />
    public ushort Opcode => 0x308C;

    /// <inheritdoc />
    public PacketDestination Destination => PacketDestination.Client;

    /// <inheritdoc />
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        session.Player.Exchange?.UpdateItems(packet);

        EventManager.FireEvent("OnUpdateExchangeItems");
    }
}
