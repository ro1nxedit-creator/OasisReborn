#nullable disable warnings
﻿using System;
using System.Collections.Generic;
using OasisReborn.Core;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Inventory.Subscriber;

internal class UseItemAtTrainplaceSubscriber
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    private static readonly List<string> _blacklistedItems = new();
    private static long _lastTick;

    public static void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnTick", OnTick);
    }

    private static void OnTick()
    {
        //Retry blacklisted items after 5 minutes
        if (TimeSpan.FromMilliseconds(Kernel.TickCount - _lastTick).Minutes >= 5)
            _blacklistedItems.Clear();

        _lastTick = Kernel.TickCount;

        if (!Kernel.Bot.Running || Kernel.Bot.Botbase.Area.Position.Region == 0)
            return;

        //Only at training place
        if (Kernel.Bot.Botbase.Area.Position.DistanceToPlayer() > 100)
            return;

        var itemsToUse = PlayerConfig.Profile.Inventory.ItemsAtTrainplace;

        foreach (var item in itemsToUse)
        {
            if (_blacklistedItems.Contains(item))
                continue;

            var invItem = Session.Player.Inventory.GetItem(item);
            if (invItem == null)
                continue;

            if (invItem.ItemSkillInUse)
                continue;

            Log.Notify($"Use [{invItem.Record.GetRealName()}] at training place");

            if (invItem.Use())
                continue;

            //e.g. overlapping with another buff
            _blacklistedItems.Add(invItem.Record.CodeName);

            Log.Warn(
                $"Can not use item [{invItem.Record.GetRealName()}] at training place. Blacklisting it for 5 minutes before next try."
            );
        }
    }
}
