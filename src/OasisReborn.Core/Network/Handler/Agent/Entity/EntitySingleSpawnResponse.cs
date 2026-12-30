#nullable disable warnings
﻿using OasisReborn.Core.Components;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntitySingleSpawnResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3015;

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
        // 0x3015 contains exactly one entity and includes the single-spawn trailer.
        session.SpawnManager.Parse(packet, isGroup: false);
    }
}
