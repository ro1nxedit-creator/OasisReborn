#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntitySourcePositionUpdate : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3028;

    /// <summary>
    ///     Invoke the packet handler
    /// </summary>
    /// <param name="packet"></param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var position = Position.FromPacket(packet);
        var uniqueId = packet.ReadUInt();

        if (uniqueId == session.Player.UniqueId)
        {
            session.Player.SetSource(position);
            return;
        }

        if (!session.SpawnManager.TryGetEntity<SpawnedEntity>(uniqueId, out var entity))
            return;

        entity.SetSource(position);
    }
}
