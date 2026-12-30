#nullable disable warnings
﻿using System;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public class NoManaPotionsHandler : AbstractTownHandler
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
        EventManager.SubscribeEvent("OnUseItem", new Action<byte>(OnUseItem));
        EventManager.SubscribeEvent("OnStartBot", OnStartBot);
    }

    private void OnStartBot()
    {
        //Check if we need to return to town right after the bot started.
        CheckForMpPotions();
    }

    /// <summary>
    ///     Cores the on use item.
    /// </summary>
    private void OnUseItem(byte slot)
    {
        if (Kernel.Bot.Running)
            CheckForMpPotions();
    }

    private void CheckForMpPotions()
    {
        if (!PlayerConfig.Profile.Protection.CheckNoMpPotions)
            return;

        if (PlayerInTownScriptRegion())
            return;

        if (Session.Player.State.LifeState == LifeState.Dead)
            return;

        var typeIdFilter = new TypeIdFilter(3, 3, 1, 2);
        if (Session.Player.Inventory.GetSumAmount(typeIdFilter) > PlayerConfig.Profile.Protection.MinMpPotionsLeft)
            return;

        Session.Player.UseReturnScroll();

        Log.WarnLang("ReturnToTownNoMana");
    }
}
