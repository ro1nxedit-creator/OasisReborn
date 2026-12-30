#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.Engine.Lure.Components;

namespace OasisReborn.Engine.Lure.Bundle;

internal class TargetBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    public void Tick()
    {
        if (!LureConfig.UseAttackingSkills && !LureConfig.UseNormalAttack)
            return;

        Session.SpawnManager.TryGetEntity<SpawnedMonster>(
            f =>
                f.AttackingPlayer == false
                && Session.SelectedEntity?.UniqueId != f.UniqueId
                && f.Position.DistanceTo(LureConfig.Area.Position) > 15
                && f.Position.DistanceTo(LureConfig.Area.Position) <= LureConfig.Area.Radius,
            out var mob
        );

        if (Session.Player.InAction)
            Session.SkillManager.CancelAction();

        mob?.TrySelect();
    }
}
