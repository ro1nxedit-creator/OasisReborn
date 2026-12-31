#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Inventory.Subscriber;

internal static class InventoryUpdateSubscriber
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    private static object _lock;

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    public static void SubscribeEvents()
    {
        _lock = new object();
        EventManager.SubscribeEvent("OnInventoryUpdate", OnInventoryUpdate);
    }

    private static void OnInventoryUpdate()
    {
        var autoSort = PlayerConfig.Profile.Inventory.AutoSort;
        if (!autoSort)
            return;

        lock (_lock)
        {
            Session.Player.Inventory.Sort();
        }
    }
}
