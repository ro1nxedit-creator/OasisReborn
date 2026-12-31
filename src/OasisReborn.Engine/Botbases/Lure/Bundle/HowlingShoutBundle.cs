#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Client.ReferenceObjects;
using OasisReborn.Core.Components;
using OasisReborn.Engine.Lure.Components;

namespace OasisReborn.Engine.Lure.Bundle;

internal class HowlingShoutBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    public void Tick()
    {
        if (Session.Player.Race != ObjectCountry.Europe)
            return;

        if (LureConfig.NoHowlingAtCenter && LureConfig.Area.Position.DistanceToPlayer() < 15)
            return;

        var howlingShout = Session
            .Player.Skills.KnownSkills.Where(s =>
                s.Record.Basic_Group == "SKILL_EU_WARRIOR_FRENZYA_TOUNT_AREA_B"
                || s.Record.Basic_Group == "SKILL_EU_WARRIOR_FRENZYA_TOUNT_AREA_A"
                || s.Record.Basic_Group == "SKILL_EU_WARRIOR_FRENZYA_TOUNT_A"
            )
            .MaxBy(s => s.Record.ID);
        if (howlingShout == null || howlingShout.CanNotBeCasted || howlingShout.HasCooldown)
            return;

        Session.SkillManager.CastBuff(howlingShout);
    }
}
