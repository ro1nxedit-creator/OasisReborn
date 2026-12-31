#nullable disable warnings
﻿using OasisReborn.Engine.Training.Bundle.Attack;
using OasisReborn.Engine.Training.Bundle.Avoidance;
using OasisReborn.Engine.Training.Bundle.Berzerk;
using OasisReborn.Engine.Training.Bundle.Buff;
using OasisReborn.Engine.Training.Bundle.Loop;
using OasisReborn.Engine.Training.Bundle.Loot;
using OasisReborn.Engine.Training.Bundle.Movement;
using OasisReborn.Engine.Training.Bundle.PartyBuffing;
using OasisReborn.Engine.Training.Bundle.Protection;
using OasisReborn.Engine.Training.Bundle.Resurrect;
using OasisReborn.Engine.Training.Bundle.Target;

namespace OasisReborn.Engine.Training.Bundle;

internal static class Bundles
{
    /// <summary>
    ///     Gets the berzerk.
    /// </summary>
    /// <value>
    ///     The berzerk.
    /// </value>
    public static BerzerkBundle Berzerk { get; } = new();

    /// <summary>
    ///     Gets the avoidance.
    /// </summary>
    /// <value>
    ///     The avoidance.
    /// </value>
    public static AvoidanceBundle Avoidance { get; } = new();

    /// <summary>
    ///     Gets the movement.
    /// </summary>
    /// <value>
    ///     The movement.
    /// </value>
    public static MovementBundle Movement { get; } = new();

    /// <summary>
    ///     Gets the buff.
    /// </summary>
    /// <value>
    ///     The buff.
    /// </value>
    public static BuffBundle Buff { get; } = new();

    /// <summary>
    ///     Gets the party buff.
    /// </summary>
    /// <value>
    ///     The party buff.
    /// </value>
    public static PartyBuffingBundle PartyBuff { get; } = new();

    /// <summary>
    ///     Gets the target.
    /// </summary>
    /// <value>
    ///     The target.
    /// </value>
    public static TargetBundle Target { get; } = new();

    /// <summary>
    ///     Gets the attack.
    /// </summary>
    /// <value>
    ///     The attack.
    /// </value>
    public static AttackBundle Attack { get; } = new();

    /// <summary>
    ///     Gets the loot.
    /// </summary>
    /// <value>
    ///     The loot.
    /// </value>
    public static LootBundle Loot { get; } = new();

    /// <summary>
    ///     Gets the loop.
    /// </summary>
    /// <value>
    ///     The loop.
    /// </value>
    public static LoopBundle Loop { get; } = new();

    /// <summary>
    ///     Gets the Resurrect.
    /// </summary>
    /// <value>
    ///     The Resurrect.
    /// </value>
    public static ResurrectBundle Resurrect { get; } = new();

    /// <summary>
    ///     Gets the Protection.
    /// </summary>
    /// <value>
    ///     The Protection.
    /// </value>
    public static ProtectionBundle Protection { get; } = new();

    /// <summary>
    ///     Reloads this instance.
    /// </summary>
    /// <summary>
    ///     Gives every bundle the session it runs in.
    /// </summary>
    public static void Attach(OasisReborn.Core.Sessions.BotSession session)
    {
        Berzerk.Session = session;
        Avoidance.Session = session;
        Movement.Session = session;
        Buff.Session = session;
        PartyBuff.Session = session;
        Target.Session = session;
        Attack.Session = session;
        Loot.Session = session;
        Loop.Session = session;
        Resurrect.Session = session;
        Protection.Session = session;

        OasisReborn.Engine.Training.Bundle.Protection.BadStateRecovery.Session = session;
        OasisReborn.Engine.Training.Bundle.Protection.HealthRecovery.Session = session;
        OasisReborn.Engine.Training.Bundle.Protection.ManaRecovery.Session = session;
    }

    public static void Reload()
    {
        Berzerk.Refresh();
        Avoidance.Refresh();
        Movement.Refresh();
        Buff.Refresh();
        PartyBuff.Refresh();
        Target.Refresh();
        Attack.Refresh();
        Loot.Refresh();
        Loop.Refresh();
        Resurrect.Refresh();
        Protection.Refresh();
    }

    public static void Stop()
    {
        Berzerk?.Stop();
        Avoidance?.Stop();
        Movement?.Stop();
        Buff?.Stop();
        PartyBuff?.Stop();
        Target?.Stop();
        Attack?.Stop();
        Loot?.Stop();
        Loop?.Stop();
        Resurrect?.Stop();
        Protection?.Stop();
    }
}
