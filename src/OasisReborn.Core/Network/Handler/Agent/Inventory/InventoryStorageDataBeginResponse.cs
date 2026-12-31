#nullable disable warnings
﻿using OasisReborn.Core.Objects.Inventory;

namespace OasisReborn.Core.Network.Handler.Agent.Inventory;

internal class InventoryStorageDataBeginResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3047;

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
        session.ChunkedPacket = new Packet(0);
        session.Player.Storage = session.Player.Storage ?? new Storage { Session = session };
        session.Player.Storage.Gold = packet.ReadULong();
    }
}
