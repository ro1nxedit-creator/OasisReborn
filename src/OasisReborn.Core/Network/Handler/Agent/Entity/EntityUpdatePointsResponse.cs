#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class PlayerUpdatePointsResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x304E;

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
        var type = packet.ReadByte();
        switch (type)
        {
            case 1: //Gold
                session.Player.Gold = packet.ReadULong();
                EventManager.FireEvent("OnUpdateGold");
                break;

            case 2: //Skill points
                session.Player.SkillPoints = packet.ReadUInt();
                EventManager.FireEvent("OnUpdateSP");
                break;

            case 4: //Berzerker
                session.Player.BerzerkPoints = packet.ReadByte();
                EventManager.FireEvent("OnUpdateBerzerkerPoints");
                break;
        }
    }
}
