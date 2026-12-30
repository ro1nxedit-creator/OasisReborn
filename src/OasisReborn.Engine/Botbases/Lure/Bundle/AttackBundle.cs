#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Engine.Lure.Components;

namespace OasisReborn.Engine.Lure.Bundle;

internal class AttackBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    private uint _lastTargetId;

    public void Tick()
    {
        if (
            Session.SelectedEntity == null
            || Session.Player.InAction
            || !Session.Player.CanAttack
            || Session.SelectedEntity.IsBehindObstacle
        )
            return;

        if (_lastTargetId == Session.SelectedEntity.UniqueId)
        {
            if (Session.Player.InAction)
                Session.SkillManager.CancelAction();

            return;
        }

        if (LureConfig.UseAttackingSkills)
        {
            var skill = Session.SkillManager.GetNextSkill();

            if (skill == null && !LureConfig.UseNormalAttack)
                return;

            Log.Status("Attacking");
            Session.SkillManager.CancelAction();

            var uniqueId = Session.SelectedEntity?.UniqueId;
            if (uniqueId == null)
                return;

            skill?.Cast(uniqueId.Value);
            _lastTargetId = uniqueId.Value;
        }

        if (LureConfig.UseNormalAttack && !Session.Player.InAction)
            Session.SkillManager.CastAutoAttack();
    }
}
