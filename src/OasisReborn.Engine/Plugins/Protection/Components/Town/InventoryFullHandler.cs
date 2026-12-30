#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public class InventoryFullHandler : AbstractTownHandler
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
        EventManager.SubscribeEvent("OnInventoryUpdate", OnUpdateInventory);
    }

    /// <summary>
    /// </summary>
    private void OnUpdateInventory()
    {
        if (!Kernel.Bot.Running)
            return;

        if (!PlayerConfig.Profile.Protection.CheckInventoryFull)
            return;

        if (!Session.Player.Inventory.Full)
            return;

        if (PlayerInTownScriptRegion())
            return;

        Log.NotifyLang("ReturnToTownInventoryFull");

        Session.Player.UseReturnScroll();
    }
}
