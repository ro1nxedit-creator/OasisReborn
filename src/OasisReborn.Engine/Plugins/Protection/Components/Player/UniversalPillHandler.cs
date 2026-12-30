#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Player;

public class UniversalPillHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    /// <summary>
    ///     Initialize the <see cref="UniversalPillHandler" />
    /// </summary>
    public void Initialize()
    {
        SubscribeEvents();
    }

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    private void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnTick", OnPlayerBadEffect);
    }

    /// <summary>
    ///     Cores the on player bad effect.
    /// </summary>
    private void OnPlayerBadEffect()
    {
        var useUniversalPill = PlayerConfig.Profile.Protection.UseUniversalPills;
        if (!useUniversalPill)
            return;

        if ((Session.Player.BadEffect & BadEffectAll.UniversallPillEffects) != 0)
            Session.Player.UseUniversalPill();

        if ((Session.Player.BadEffect & BadEffectAll.PurificationPillEffects) != 0)
            Session.Player.UsePurificationPill();
    }
}
