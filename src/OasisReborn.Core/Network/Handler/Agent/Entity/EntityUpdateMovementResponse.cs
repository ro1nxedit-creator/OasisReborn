#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityUpdateMovementResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB021;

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

        var movement = Movement.MotionFromPacket(packet);
        if (uniqueId == session.Player.UniqueId)
        {
            // Set source from movement
            if (movement.HasSource)
                session.Player.SetSource(movement.Source);

            if (movement.HasAngle)
            {
                // Movement through angle
                session.Player.Move(movement.Angle);
                EventManager.FireEvent("OnPlayerMoveAngle");

                return;
            }

            // Movement through click
            session.Player.Move(movement.Destination);
            EventManager.FireEvent("OnPlayerMove");

            return;
        }

        if (!session.SpawnManager.TryGetEntity<SpawnedEntity>(uniqueId, out var entity))
            return;

        // Set source from movement
        if (movement.HasSource)
            entity.SetSource(movement.Source);

        if (movement.HasAngle)
        {
            // Movement through angle
            entity.Move(movement.Angle);
            EventManager.FireEvent("OnEntityMoveAngle", uniqueId);

            return;
        }

        if (session.Player.Vehicle?.UniqueId == uniqueId)
            EventManager.FireEvent("OnVehicleMove");
        else
            EventManager.FireEvent("OnEntityMove", uniqueId);

        // Movement through click
        entity.Move(movement.Destination);
    }
}
