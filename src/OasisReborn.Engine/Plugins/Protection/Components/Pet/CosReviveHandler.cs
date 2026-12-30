#nullable disable warnings
﻿using System;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Pet;

public class CosReviveHandler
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
        EventManager.SubscribeEvent("OnUpdateInventoryItem", new Action<byte>(OnItemUpdate));
        EventManager.SubscribeEvent("OnStartBot", OnStartBot);
    }

    /// <summary>
    /// </summary>
    /// <param name="slot">The slot.</param>
    private void OnItemUpdate(byte slot)
    {
        if (!Kernel.Bot.Running)
            return;

        if (!PlayerConfig.Profile.Protection.AutoReviveAttackPet)
            return;

        var item = Session.Player.Inventory.GetItemAt(slot);
        if (item == null)
            return;

        var itemRecord = item.Record;

        if (!itemRecord.IsPet)
            return;

        if (item.State != InventoryItemState.Dead)
            return;

        System.Threading.Thread.Sleep(5000);

        if (itemRecord.IsGrowthPet)
            Session.Player.ReviveGrowth();

        if (item.Record.IsFellowPet)
            Session.Player.ReviveFellow();
    }

    /// <summary>
    /// </summary>
    private void OnStartBot()
    {
        if (!Kernel.Bot.Running)
            return;

        if (!PlayerConfig.Profile.Protection.AutoReviveAttackPet)
            return;

        if (Session.Player.ReviveFellow())
            return;

        Session.Player.ReviveGrowth();
    }
}
