#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityUpdatePositionResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB023;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var uniqueId = packet.ReadUInt();
        var position = Position.FromPacket(packet);
        if (uniqueId == session.Player.UniqueId)
        {
            session.Player.StopMoving(position);

            return;
        }

        if (!session.SpawnManager.TryGetEntity<SpawnedEntity>(uniqueId, out var entity))
            return;

        entity.StopMoving(position);
    }
}
