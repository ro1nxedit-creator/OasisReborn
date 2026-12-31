#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Training.Bundle.Protection;

internal class BadStateRecovery
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public static bool Active => PlayerConfig.Profile.Protection.UseBadStatusSkill;
    public static uint SkillId => PlayerConfig.Profile.Protection.BadStatusSkillId ?? 0;
    public static uint SkillIdForUniversall => SkillId;
    public static uint SkillIdForPurification => SkillId;
    public static bool IsInBadStatus => IsUniversall || IsPurification;

    public static bool IsUniversall => (Session.Player.BadEffect & BadEffectAll.UniversallPillEffects) != 0;
    public static bool IsPurification => (Session.Player.BadEffect & BadEffectAll.PurificationPillEffects) != 0;
}
