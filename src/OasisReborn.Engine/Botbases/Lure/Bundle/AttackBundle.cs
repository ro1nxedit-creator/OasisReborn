#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Engine.Lure.Components;

namespace OasisReborn.Engine.Lure.Bundle;

internal static class AttackBundle
{
    private static uint _lastTargetId;

    public static void Tick()
    {
        if (
            Game.SelectedEntity == null
            || Game.Player.InAction
            || !Game.Player.CanAttack
            || Game.SelectedEntity.IsBehindObstacle
        )
            return;

        if (_lastTargetId == Game.SelectedEntity.UniqueId)
        {
            if (Game.Player.InAction)
                Game.SkillManager.CancelAction();

            return;
        }

        if (LureConfig.UseAttackingSkills)
        {
            var skill = Game.SkillManager.GetNextSkill();

            if (skill == null && !LureConfig.UseNormalAttack)
                return;

            Log.Status("Attacking");
            Game.SkillManager.CancelAction();

            var uniqueId = Game.SelectedEntity?.UniqueId;
            if (uniqueId == null)
                return;

            skill?.Cast(uniqueId.Value);
            _lastTargetId = uniqueId.Value;
        }

        if (LureConfig.UseNormalAttack && !Game.Player.InAction)
            Game.SkillManager.CastAutoAttack();
    }
}
