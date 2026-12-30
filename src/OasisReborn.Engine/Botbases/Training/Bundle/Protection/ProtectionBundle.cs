#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Training.Bundle.Protection;

internal class ProtectionBundle : IBundle
{
    public void Invoke()
    {
        if (HealthRecovery.Active && HealthRecovery.Value > HealthRecovery.Current && !IsActive(HealthRecovery.SkillId))
            if ((Game.Player.BadEffect & BadEffect.Zombie) != BadEffect.Zombie) // is it need?
                Game.SkillManager.CastBuff(Game.Player.Skills.GetSkillInfoById(HealthRecovery.SkillId));

        if (ManaRecovery.Active && ManaRecovery.Value > ManaRecovery.Current && !IsActive(ManaRecovery.SkillId))
            Game.SkillManager.CastBuff(Game.Player.Skills.GetSkillInfoById(ManaRecovery.SkillId));

        if (BadStateRecovery.Active)
        {
            if (BadStateRecovery.IsUniversall && !IsActive(BadStateRecovery.SkillIdForUniversall))
                Game.SkillManager.CastBuff(Game.Player.Skills.GetSkillInfoById(BadStateRecovery.SkillIdForUniversall));

            if (BadStateRecovery.IsPurification && !IsActive(BadStateRecovery.SkillIdForPurification))
                Game.SkillManager.CastBuff(Game.Player.Skills.GetSkillInfoById(BadStateRecovery.SkillIdForPurification));
        }
    }

    private bool IsActive(uint skillId)
    {
        var skill = Game.Player.Skills.GetSkillInfoById(skillId);
        return Game.Player.State.HasActiveBuff(skill, out _);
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
