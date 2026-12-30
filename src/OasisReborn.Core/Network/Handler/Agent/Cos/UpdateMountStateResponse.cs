#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent;

internal class UpdateMountStateResponse : IPacketHandler
{
    #region Methods

    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        if (packet.ReadByte() != 0x01)
            return;

        var ownerUniqueId = packet.ReadUInt();
        var isMounted = packet.ReadBool();
        var cosUniqueId = packet.ReadUInt();

        if (ownerUniqueId == session.Player.UniqueId)
        {
            if (!isMounted)
            {
                session.Player.Vehicle = null;
                session.Player.Transport = null;

                return;
            }

            if (cosUniqueId == session.Player.Transport?.UniqueId)
                session.Player.Vehicle = session.Player.Transport;

            if (cosUniqueId == session.Player.JobTransport?.UniqueId)
                session.Player.Vehicle = session.Player.JobTransport;

            // Vsro private servers uses the attack pet like pet2
            if (cosUniqueId == session.Player.Growth?.UniqueId)
                session.Player.Vehicle = session.Player.Growth;

            if (cosUniqueId == session.Player.Fellow?.UniqueId)
                session.Player.Vehicle = session.Player.Fellow;

            var bionicPosition = session.Player.Vehicle.Bionic.Position;
            session.Player.Vehicle.StopMoving(bionicPosition);
            session.Player.StopMoving(bionicPosition);
        }

        //Assertion: only player's are supported to have active vehicles. Think it's the same in the client.
        if (!session.SpawnManager.TryGetEntity<SpawnedPlayer>(ownerUniqueId, out var owner))
            return;

        if (!session.SpawnManager.TryGetEntity<SpawnedCos>(cosUniqueId, out var cos))
            return;

        owner.OnTransport = isMounted;
        owner.TransportUniqueId = cosUniqueId;

        EventManager.FireEvent("OnEntityMountTransport", owner, cos, isMounted);
    }

    #endregion Methods

    #region Properties

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB0CB;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    #endregion Properties
}
