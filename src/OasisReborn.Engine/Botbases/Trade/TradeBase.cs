#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Trade.Bundle;
using OasisReborn.Engine.Trade.Components.Scripting;

namespace OasisReborn.Engine.Trade;

public class TradeBase : IBotbase
{
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public static bool IsActive => Kernel.Bot?.Botbase.Name == "OasisReborn.Engine.Trade" && Kernel.Bot.Running;
    public string Name => "OasisReborn.Engine.Trade";
    public Area Area => new();

    /// <summary>
    ///     Ticks this instance. It's the botbase main-loop
    /// </summary>
    public void Tick()
    {
        if (!Session.Ready || Session.Player == null)
            return;

        Bundles.Tick();
    }

    /// <summary>
    ///     Starts this instance.
    /// </summary>
    public void Start()
    {
        if (!AssertPlayerIsTrader())
        {
            Log.Error("[Trade] The active character can't trade goods! Make sure that you have the correct job and suit equipped.");
            Kernel.Bot.Stop();

            return;
        }

        Bundles.Start();
    }

    /// <summary>
    ///     Stops this instance.
    /// </summary>
    public void Stop()
    {
        Bundles.Stop();
    }

    /// <summary>
    ///     Triggered after the botbase was registered to the kernel.
    /// </summary>
    public void Register()
    {
        Log.Debug("[Trade] Botbase registered to the kernel!");

        Session.ScriptManager.CommandHandlers.Add(new BuyGoodsScriptCommand());

        Bundles.Initialize(Session);
    }

    /// <summary>
    ///     Returns a value indicating if the active character is a trader
    /// </summary>
    /// <returns></returns>
    private bool AssertPlayerIsTrader()
    {
        if (Session.Player == null)
            return false;

        var gameIsJob2 = Session.ClientType > GameClientType.Vietnam;
        if (!gameIsJob2 && Session.Player.JobInformation is not { Type: JobType.Trade })
            return false;
        else if (gameIsJob2 && Session.Player.JobInformation is { Type: JobType.None })
            return false;

        if (Session.Player.Inventory.GetEquippedPartItems().FirstOrDefault(i => i.Record.IsJobOutfit) == null)
            return false;

        return true;
    }
}
