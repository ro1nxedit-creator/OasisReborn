#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Exchange;

namespace OasisReborn.Core.Network.Handler.Agent.Exchange;

internal class ExchangeStartedResponse : IPacketHandler
{
    /// <inheritdoc />
    public ushort Opcode => 0x3085;

    /// <inheritdoc />
    public PacketDestination Destination => PacketDestination.Client;

    /// <inheritdoc />
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var playerUniqueId = packet.ReadUInt();
        session.Player.Exchange = new ExchangeInstance(playerUniqueId) { Session = session };

        Log.Notify($"Started exchanging with the player {session.Player.Exchange.ExchangePlayer.Name}");

        EventManager.FireEvent("OnStartExchange");
    }
}
