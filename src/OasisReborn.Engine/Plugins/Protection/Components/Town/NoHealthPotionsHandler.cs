#nullable disable warnings
﻿using System;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public class NoHealthPotionsHandler : AbstractTownHandler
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
        CheckForHpPotions();
    }

    /// <summary>
    ///     Cores the on use item.
    /// </summary>
    private void OnUseItem(byte slot)
    {
        if (Kernel.Bot.Running)
            CheckForHpPotions();
    }

    private void CheckForHpPotions()
    {
        if (!PlayerConfig.Profile.Protection.CheckNoHpPotions)
            return;

        if (PlayerInTownScriptRegion())
            return;

        if (Session.Player.State.LifeState == LifeState.Dead)
            return;

        var typeIdFilter = new TypeIdFilter(3, 3, 1, 1);
        if (Session.Player.Inventory.GetSumAmount(typeIdFilter) > PlayerConfig.Profile.Protection.MinHpPotionsLeft)
            return;

        Session.Player.UseReturnScroll();

        Log.WarnLang("ReturnToTownNoHealth");
    }
}
