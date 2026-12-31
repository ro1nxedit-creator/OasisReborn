#nullable disable warnings
﻿using OasisReborn.Core;

namespace OasisReborn.Engine.Training.Bundle.Protection;

internal class HealthRecovery
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public static bool Active => PlayerConfig.Profile.Protection.UseSkillHp;
    public static int Value => PlayerConfig.Profile.Protection.MinSkillHpPercent;
    public static uint SkillId => PlayerConfig.Profile.Protection.HpSkillId ?? 0;
    public static double Current => 100.0 * Session.Player.Health / Session.Player.MaximumHealth;
}
