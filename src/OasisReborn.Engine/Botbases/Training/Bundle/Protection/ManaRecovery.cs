#nullable disable warnings
﻿using OasisReborn.Core;

namespace OasisReborn.Engine.Training.Bundle.Protection;

internal class ManaRecovery
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public static bool Active => PlayerConfig.Profile.Protection.UseSkillMp;
    public static int Value => PlayerConfig.Profile.Protection.MinSkillMpPercent;
    public static uint SkillId => PlayerConfig.Profile.Protection.MpSkillId ?? 0;
    public static double Current => 100.0 * Session.Player.Mana / Session.Player.MaximumMana;
}
