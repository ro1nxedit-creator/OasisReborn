#nullable disable warnings
﻿using System.Linq;
using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public class DeadHandler : AbstractTownHandler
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
        EventManager.SubscribeEvent("OnPlayerDied", OnPlayerDied);
    }

    /// <summary>
    ///     Cores the entity life state changed.
    /// </summary>
    /// <param name="uniqueId">The unique identifier.</param>
    private async void OnPlayerDied()
    {
        if (!Kernel.Bot.Running)
            return;

        if (Session.Player.Level < 10)
        {
            await Task.Delay(5000);
            var upPacket = new Packet(0x3053);
            upPacket.WriteByte(2);
            Session.Packets.SendPacket(upPacket, PacketDestination.Server);
            return;
        }

        if (!PlayerConfig.Profile.Protection.CheckDead)
            return;

        if (Session.Player.State.LifeState != LifeState.Dead)
            return;

        var itemsToUse = PlayerConfig.Profile.Inventory.AutoUseAccordingToPurpose;
        var inventoryItem = Session.Player.Inventory.GetItem(new TypeIdFilter(3, 3, 13, 6), p =>
            itemsToUse.Contains(p.Record.CodeName)
        );
        if (inventoryItem != null)
        {
            inventoryItem.Use();
            return;
        }

        var timeOut = PlayerConfig.Profile.Protection.DeadTimeoutSeconds;

        Log.WarnLang("ResurrectSPointSeconds", timeOut);

        await Task.Delay(timeOut * 1000);

        if (Session.Player.State.LifeState != LifeState.Dead)
            return;

        var packet = new Packet(0x3053);
        packet.WriteByte(1);
        Session.Packets.SendPacket(packet, PacketDestination.Server); //Only works if not teleporting at that moment
    }
}
