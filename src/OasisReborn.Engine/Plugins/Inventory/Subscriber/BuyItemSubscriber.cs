#nullable disable warnings
﻿using System;
using OasisReborn.Core;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Inventory.Subscriber;

internal class BuyItemSubscriber
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    public static void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnBuyItem", new Action<byte, uint>(OnBuyItem));
    }

    private static void OnBuyItem(byte slot, uint entityId)
    {
        if (entityId != Session.Player.UniqueId)
            return;

        var itemAtSlot = Session.Player.Inventory.GetItemAt(slot);

        //Only stackable items
        if (itemAtSlot?.Record.MaxStack == 1 || itemAtSlot?.Record.MaxStack == 0)
            return;

        var itemsOfSameKind = Session.Player.Inventory.GetNormalPartItems(itemAtSlot.ItemId);
        if (itemsOfSameKind.Count == 1)
            return;

        foreach (var item in itemsOfSameKind)
        {
            if (item.Slot == slot)
                continue;

            if (item.Record.MaxStack - item.Amount >= itemAtSlot.Amount)
            {
                Log.Debug(
                    $"Merging item {itemAtSlot.Record.GetRealName()} ({itemAtSlot.Amount}) with {item.Record.GetRealName()} ({item.Amount})"
                );
                Session.Player.Inventory.MoveItem(slot, item.Slot, item.Amount);
                break;
            }
        }
    }
}
