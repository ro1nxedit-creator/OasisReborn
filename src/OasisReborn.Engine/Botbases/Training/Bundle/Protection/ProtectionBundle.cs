#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Training.Bundle.Protection;

internal class ProtectionBundle : IBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    public void Invoke()
    {
        if (HealthRecovery.Active && HealthRecovery.Value > HealthRecovery.Current && !IsActive(HealthRecovery.SkillId))
            if ((Session.Player.BadEffect & BadEffect.Zombie) != BadEffect.Zombie) // is it need?
                Session.SkillManager.CastBuff(Session.Player.Skills.GetSkillInfoById(HealthRecovery.SkillId));

        if (ManaRecovery.Active && ManaRecovery.Value > ManaRecovery.Current && !IsActive(ManaRecovery.SkillId))
            Session.SkillManager.CastBuff(Session.Player.Skills.GetSkillInfoById(ManaRecovery.SkillId));

        if (BadStateRecovery.Active)
        {
            if (BadStateRecovery.IsUniversall && !IsActive(BadStateRecovery.SkillIdForUniversall))
                Session.SkillManager.CastBuff(Session.Player.Skills.GetSkillInfoById(BadStateRecovery.SkillIdForUniversall));

            if (BadStateRecovery.IsPurification && !IsActive(BadStateRecovery.SkillIdForPurification))
                Session.SkillManager.CastBuff(Session.Player.Skills.GetSkillInfoById(BadStateRecovery.SkillIdForPurification));
        }
    }

    private bool IsActive(uint skillId)
    {
        var skill = Session.Player.Skills.GetSkillInfoById(skillId);
        return Session.Player.State.HasActiveBuff(skill, out _);
    }

    public void Refresh()
    {
        //Nothing to do
    }

    public void Stop()
    {
        //Nothing to do
    }
}
