#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Skill;

namespace OasisReborn.Core.Network.Handler.Agent.Skill;

internal class SkillLearnResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB0A1;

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
        var result = packet.ReadByte();
        if (result != 1)
            return;

        var skillId = packet.ReadUInt();
        var skill = session.ReferenceManager.GetRefSkill(skillId);

        var existingSkill = session.Player.Skills.GetSkillRecordByName(skill.GetRealName());
        if (existingSkill == null)
        {
            var skillInfo = new SkillInfo(skillId, true) { Session = session };

            session.Player.Skills.KnownSkills.Add(skillInfo);
            EventManager.FireEvent("OnSkillLearned", skillInfo);
        }
        else
        {
            var oldSkill = new SkillInfo(existingSkill.Id, false);
            existingSkill.Id = skillId;
            EventManager.FireEvent("OnSkillUpgraded", oldSkill, existingSkill);
        }
    }
}
