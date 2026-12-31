#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Lure.Bundle;
using OasisReborn.Engine.Lure.Components;

namespace OasisReborn.Engine.Lure;

public class LureBotbase : IBotbase
{
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    private readonly AttackBundle _attackBundle = new();
    private readonly MovementBundle _movementBundle = new();
    private readonly TargetBundle _targetBundle = new();
    private readonly HowlingShoutBundle _howlingShoutBundle = new();

    private bool _interrupted;
    public string Name => "OasisReborn.Engine.Lure";
    public Area Area => LureConfig.Area;

    /// <summary>
    ///     Ticks this instance. It's the botbase main-loop
    /// </summary>
    public void Tick()
    {
        if (!Kernel.Bot.Running)
            return;

        if (Session.PickupManager.RunningPlayerPickup)
            return;

        if (Area.Position.DistanceToPlayer() > 80)
        {
            if (!Session.ScriptManager.Running)
                EventManager.FireEvent("Bundle.Loop.Start");

            EventManager.FireEvent("Bundle.Loop.Invoke");

            return;
        }

        EventManager.FireEvent("Bundle.Resurrect.Invoke");
        EventManager.FireEvent("Bundle.Buff.Invoke");
        EventManager.FireEvent("Bundle.PartyBuffing.Invoke");

        var interruptMessage = LoopConditionValidator.CheckLoopConditions();
        if (interruptMessage != null)
        {
            Session.ScriptManager.Stop();

            if (LureConfig.Area.Position.DistanceToPlayer() > 2)
                Session.Player.MoveTo(LureConfig.Area.Position);

            if (!_interrupted)
                Log.Warn(interruptMessage);

            _interrupted = true;

            return;
        }

        _interrupted = false;

        if (Session.Player.HasActiveVehicle)
            Session.Player.Vehicle.Dismount();

        if (LureConfig.UseHowlingShout)
            _howlingShoutBundle.Tick();

        _targetBundle.Tick();
        _attackBundle.Tick();
        _movementBundle.Tick();

        if (!Session.PickupManager.RunningPlayerPickup && !Session.PickupManager.RunningAbilityPetPickup)
            EventManager.FireEvent("Bundle.Loot.Invoke");
    }

    /// <summary>
    ///     Starts this instance.
    /// </summary>
    public void Start()
    {
        Log.Notify("[Lure] bot started!");
    }

    /// <summary>
    ///     Stops this instance.
    /// </summary>
    public void Stop()
    {
        EventManager.FireEvent("Bundle.Loop.Stop");
        EventManager.FireEvent("Bundle.Loot.Stop");
        EventManager.FireEvent("Bundle.PartyBuffing.Stop");
        EventManager.FireEvent("Bundle.Buff.Stop");

        Log.Notify("[Lure] bot stopped!");
    }

    public void Register()
    {
        LoopConditionValidator.Session = Session;
        LureConfig.Session = Session;

        _attackBundle.Session = Session;
        _movementBundle.Session = Session;
        _targetBundle.Session = Session;
        _howlingShoutBundle.Session = Session;

        Log.Debug("[Lure] Botbase registered to the kernel!");
    }
}
