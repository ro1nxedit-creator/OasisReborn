#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Skill;

internal class SkillMasteryWithdrawResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB203;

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
        if (packet.ReadByte() != 0x01)
            return;

        var masteryId = packet.ReadUInt();
        var level = packet.ReadByte();

        session.Player.Skills.UpdateMasteryLevel(masteryId, level);
        Log.Notify(
            $"The mastery [{session.Player.Skills.GetMasteryInfoById(masteryId).Record.Name}] was withdrawn to [lv.{level}]"
        );
        EventManager.FireEvent("OnWithdrawMastery", masteryId, level);
    }
}
