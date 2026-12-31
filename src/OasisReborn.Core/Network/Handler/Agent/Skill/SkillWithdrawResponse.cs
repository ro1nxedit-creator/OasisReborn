#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Skill;

namespace OasisReborn.Core.Network.Handler.Agent.Skill;

internal class SkillWithdrawResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB202;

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
        if (packet.ReadByte() != 1)
        {
            session.Player.Skills.PendingWithdrawSkill = 0;
            return;
        }

        var skillId = packet.ReadUInt(); //the new skill's id

        var oldSkill = session.Player.Skills.GetSkillInfoById(session.Player.Skills.PendingWithdrawSkill);
        if (oldSkill == null)
            return;

        var newSkill = new SkillInfo(skillId, true) { Session = session };

        session.Player.Skills.RemoveSkillById(oldSkill.Id);

        if (skillId != oldSkill.Id)
            session.Player.Skills.KnownSkills.Add(newSkill);

        session.Player.Skills.PendingWithdrawSkill = 0;
        EventManager.FireEvent("OnWithdrawSkill", oldSkill, newSkill);
    }
}
