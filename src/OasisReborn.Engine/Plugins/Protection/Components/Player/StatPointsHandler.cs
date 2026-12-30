#nullable disable warnings
﻿using System;
using System.Threading;
using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.Protection.Components.Player;

public class StatPointsHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    public bool CancellationRequested;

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
        EventManager.SubscribeEvent("OnLevelUp", new Action<byte>(OnPlayerLevelUp));
    }

    /// <summary>
    ///     Cores the on player level up.
    /// </summary>
    private void OnPlayerLevelUp(byte oldLevel)
    {
        var enabledIfBotIsStopped = PlayerConfig.Profile.Protection.IncreaseWhenBotStopped;
        if (!Kernel.Bot.Running && !enabledIfBotIsStopped)
            return;

        var levelUps = Session.Player.Level - oldLevel;

        Task.Run(() => IncreaseStatPoints(levelUps));
    }

    public void IncreaseStatPoints(int stepCount)
    {
        var incStr = PlayerConfig.Profile.Protection.AutoIncreaseStr;
        var incInt = PlayerConfig.Profile.Protection.AutoIncreaseInt;

        var numStr = PlayerConfig.Profile.Protection.PointsToStr;
        var numInt = PlayerConfig.Profile.Protection.PointsToInt;

        for (var iLevelUp = 0; iLevelUp < stepCount; iLevelUp++)
        {
            if (CancellationRequested)
                return;
            if (incStr && numStr > 0)
                for (var i = 0; i < numStr; i++)
                {
                    if (CancellationRequested)
                        return;

                    Log.Notify($"Auto. increasing stat STR to {Session.Player.Strength + 1}");

                    IncreaseStr();

                    //Make sure the user has time to cancel, otherwise it's just too fast (but would still work due to the callback await)
                    Thread.Sleep(500);
                }

            if (incInt && numInt > 0)
                for (var i = 0; i < numInt; i++)
                {
                    if (CancellationRequested)
                        return;

                    Log.Notify($"Auto. increasing stat INT to {Session.Player.Intelligence + 1}");

                    IncreaseInt();

                    Thread.Sleep(500);
                }
        }
    }

    /// <summary>
    ///     Sends the STR increase packet to the server
    /// </summary>
    private void IncreaseStr()
    {
        if (Session.Player.StatPoints == 0)
        {
            Log.Debug("Could not invest stat point: The player does not have enough points to invest.");

            return;
        }

        var callback = new AwaitCallback(null, 0xB050);

        var packet = new Packet(0x7050);

        Session.Packets.SendPacket(packet, PacketDestination.Server, callback);
        callback.AwaitResponse(1000);
    }

    /// <summary>
    ///     Sends the INT increase packet to the server
    /// </summary>
    private void IncreaseInt()
    {
        if (Session.Player.StatPoints == 0)
        {
            Log.Debug("Could not invest stat point: The player does not have enough points to invest.");

            return;
        }

        var callback = new AwaitCallback(null, 0xB051);

        var packet = new Packet(0x7051);

        Session.Packets.SendPacket(packet, PacketDestination.Server, callback);
        callback.AwaitResponse(1000);
    }
}
