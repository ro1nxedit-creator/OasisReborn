#nullable disable warnings
﻿using System;
using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityUpdateExperienceResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3056;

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
        packet.ReadUInt(); //Mobs unique ID!

        long experienceAmount;

        if (session.ClientType >= GameClientType.Thailand)
            experienceAmount = packet.ReadLong();
        else
            experienceAmount = packet.ReadUInt();

        session.Player.Experience += experienceAmount;

        var iLevel = session.Player.Level;
        var oldLevel = session.Player.Level;

        while (session.Player.Experience > session.ReferenceManager.GetRefLevel(iLevel).Exp_C)
        {
            session.Player.Experience -= session.ReferenceManager.GetRefLevel(iLevel).Exp_C;
            iLevel++;
        }

        if (session.Player.Level < iLevel)
        {
            session.Player.StatPoints += Convert.ToUInt16((iLevel - oldLevel) * 3);
            session.Player.Level = iLevel;

            Log.Notify($"Congratulations, your level has increased to lv.{session.Player.Level}");

            EventManager.FireEvent("OnLevelUp", oldLevel);
        }

        EventManager.FireEvent("OnExpSpUpdate");
    }
}
