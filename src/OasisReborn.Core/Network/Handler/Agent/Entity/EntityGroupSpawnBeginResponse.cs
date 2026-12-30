#nullable disable warnings
﻿using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityGroupSpawnBeginResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3017;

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
        session.SpawnInfo = new SpawnPacketInfo
        {
            Packet = new Packet(0x3019),
            Type = packet.ReadByte(),
            Amount =
                session.ClientType >= GameClientType.Chinese && session.ClientType != GameClientType.Rigid
                    ? packet.ReadULong()
                    : packet.ReadUShort(),
        };
    }
}
