#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityAnimationPromoteResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3054;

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

        if (session.Player.HasActiveAttackPet && uniqueId == session.Player.Growth.UniqueId)
            EventManager.FireEvent("OnGrowthLevelUp");
        else if (session.Player.HasActiveFellowPet && uniqueId == session.Player.Fellow.UniqueId)
            EventManager.FireEvent("OnFellowLevelUp");
    }
}
