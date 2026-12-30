#nullable disable warnings
﻿using System;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public class NoManaPotionsHandler : AbstractTownHandler
{
    /// <summary>
    ///     Initializes this instance.
    /// </summary>
    public static void Initialize()
    {
        SubscribeEvents();
    }

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    private static void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnUseItem", new Action<byte>(OnUseItem));
        EventManager.SubscribeEvent("OnStartBot", OnStartBot);
    }

    private static void OnStartBot()
    {
        //Check if we need to return to town right after the bot started.
        CheckForMpPotions();
    }

    /// <summary>
    ///     Cores the on use item.
    /// </summary>
    private static void OnUseItem(byte slot)
    {
        if (Kernel.Bot.Running)
            CheckForMpPotions();
    }

    private static void CheckForMpPotions()
    {
        if (!PlayerConfig.Profile.Protection.CheckNoMpPotions)
            return;

        if (PlayerInTownScriptRegion())
            return;

        if (Game.Player.State.LifeState == LifeState.Dead)
            return;

        var typeIdFilter = new TypeIdFilter(3, 3, 1, 2);
        if (Game.Player.Inventory.GetSumAmount(typeIdFilter) > PlayerConfig.Profile.Protection.MinMpPotionsLeft)
            return;

        Game.Player.UseReturnScroll();

        Log.WarnLang("ReturnToTownNoMana");
    }
}
