#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Exchange;

namespace OasisReborn.Core.Network.Handler.Agent.Exchange;

internal class ExchangeStartResponse : IPacketHandler
{
    /// <inheritdoc />
    public ushort Opcode => 0xB081;

    /// <inheritdoc />
    public PacketDestination Destination => PacketDestination.Client;

    /// <inheritdoc />
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        if (packet.ReadByte() != 1)
            return;

        var playerUniqueId = packet.ReadUInt();
        session.Player.Exchange = new ExchangeInstance(playerUniqueId) { Session = session };

        Log.Notify($"Started exchanging with the player {session.Player.Exchange.ExchangePlayer.Name}");

        EventManager.FireEvent("OnStartExchange");
    }
}
