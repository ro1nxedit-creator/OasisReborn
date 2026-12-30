#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Pet;

internal class CosBadStatusHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    /// <summary>
    ///     Initializes this instance.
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
        EventManager.SubscribeEvent("OnTick", OnTick);
    }

    /// <summary>
    ///     <inheritdoc />
    /// </summary>
    private void OnTick()
    {
        if (!PlayerConfig.Profile.Protection.UseAbnormalStatePotion)
            return;

        if (
            Session.Player.Growth != null
            && (
                (Session.Player.Growth.BadEffect & BadEffectAll.UniversallPillEffects) != 0
                || (Session.Player.Growth.BadEffect & BadEffectAll.PurificationPillEffects) != 0
            )
        )
            Session.Player.Growth.UseBadStatusPotion();

        if (Session.Player.Fellow != null && (Session.Player.Fellow.BadEffect & BadEffectAll.UniversallPillEffects) != 0)
            Session.Player.Fellow.UseBadStatusPotion(); //PurificationPillEffects are not removed on fellow by pills

        if (
            Session.Player.Transport != null
            && (
                (Session.Player.Transport.BadEffect & BadEffectAll.UniversallPillEffects) != 0
                || (Session.Player.Transport.BadEffect & BadEffectAll.PurificationPillEffects) != 0
            )
        )
            Session.Player.Transport.UseBadStatusPotion();

        if (
            Session.Player.JobTransport != null
            && (
                (Session.Player.JobTransport.BadEffect & BadEffectAll.UniversallPillEffects) != 0
                || (Session.Player.JobTransport.BadEffect & BadEffectAll.PurificationPillEffects) != 0
            )
        )
            Session.Player.JobTransport.UseBadStatusPotion();
    }
}
