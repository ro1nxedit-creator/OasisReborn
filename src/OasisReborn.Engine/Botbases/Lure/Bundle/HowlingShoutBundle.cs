#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Client.ReferenceObjects;
using OasisReborn.Core.Components;
using OasisReborn.Engine.Lure.Components;

namespace OasisReborn.Engine.Lure.Bundle;

internal static class HowlingShoutBundle
{
    public static void Tick()
    {
        if (Game.Player.Race != ObjectCountry.Europe)
            return;

        if (LureConfig.NoHowlingAtCenter && LureConfig.Area.Position.DistanceToPlayer() < 15)
            return;

        var howlingShout = Game
            .Player.Skills.KnownSkills.Where(s =>
                s.Record.Basic_Group == "SKILL_EU_WARRIOR_FRENZYA_TOUNT_AREA_B"
                || s.Record.Basic_Group == "SKILL_EU_WARRIOR_FRENZYA_TOUNT_AREA_A"
                || s.Record.Basic_Group == "SKILL_EU_WARRIOR_FRENZYA_TOUNT_A"
            )
            .MaxBy(s => s.Record.ID);
        if (howlingShout == null || howlingShout.CanNotBeCasted || howlingShout.HasCooldown)
            return;

        Game.SkillManager.CastBuff(howlingShout);
    }
}
