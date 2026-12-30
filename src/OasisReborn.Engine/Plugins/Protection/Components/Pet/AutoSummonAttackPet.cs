#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Pet;

public class AutoSummonAttackPet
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
        EventManager.SubscribeEvent("OnKillSelectedEnemy", OnKillSelectedEnemy);
        EventManager.SubscribeEvent("OnStartBot", OnStartBot);
    }

    /// <summary>
    /// </summary>
    /// <param name="uniqueId">The unique identifier.</param>
    private void OnKillSelectedEnemy()
    {
        if (!Kernel.Bot.Running)
            return;

        if (Session.Player.State.LifeState == LifeState.Dead)
            return;

        if (Session.Player.Growth != null || Session.Player.Fellow != null)
            return;

        if (!PlayerConfig.Profile.Protection.AutoSummonAttackPet)
            return;

        //if (Session.Player.State.BattleState != BattleState.InPeace)
        //    return;

        if (Session.Player.SummonFellow())
            return;

        Session.Player.SummonGrowth();
    }

    /// <summary>
    /// </summary>
    private void OnStartBot()
    {
        if (Session.Player.Growth != null || Session.Player.Fellow != null)
            return;

        if (!PlayerConfig.Profile.Protection.AutoSummonAttackPet)
            return;

        if (Session.Player.State.BattleState != BattleState.InPeace)
            return;

        if (Session.Player.SummonFellow())
            return;

        Session.Player.SummonGrowth();
    }
}
