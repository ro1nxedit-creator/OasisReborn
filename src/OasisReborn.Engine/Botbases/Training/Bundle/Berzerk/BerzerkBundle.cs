#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Engine.Training.Bundle.Berzerk;

internal class BerzerkBundle : IBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    /// <summary>
    ///     Gets or sets the configuration.
    /// </summary>
    /// <value>
    ///     The configuration.
    /// </value>
    public BerzerkConfig Config { get; set; }

    /// <summary>
    ///     Invokes this instance.
    /// </summary>
    /// <exception cref="System.NotImplementedException"></exception>
    public void Invoke()
    {
        if (!Session.Player.CanEnterBerzerk || Session.Player.HasActiveVehicle)
            return;

        if (Config.WhenFull)
        {
            Session.Player.EnterBerzerkMode();

            return;
        }

        if (Config.SurroundedByMonsters)
        {
            var mobAmount = Session.SpawnManager.Count<SpawnedMonster>(m => m.AttackingPlayer && m.DistanceToPlayer < 20);
            if (mobAmount >= Config.SurroundingMonsterAmount)
            {
                Session.Player.EnterBerzerkMode();
                return;
            }
        }

        if (Config.WhenTargetSpecificRartiyMonster)
        {
            if (Session.SelectedEntity is SpawnedMonster e && Bundles.Avoidance.UseBerserkOnMonster(e.Rarity))
            {
                Session.Player.EnterBerzerkMode();
                return;
            }
        }

        if (!Config.BeeingAttackedByAwareMonster)
            return;

        if (Session.SelectedEntity is not SpawnedMonster entity)
            return;

        if (Bundles.Avoidance.AvoidMonster(entity.Rarity))
            Session.Player.EnterBerzerkMode();
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        Config = new BerzerkConfig
        {
            WhenFull = PlayerConfig.Profile.Training.BerserkWhenFull,
            BeeingAttackedByAwareMonster = PlayerConfig.Profile.Training.BerserkAvoidance,
            SurroundedByMonsters = PlayerConfig.Profile.Training.BerserkOnMonsterAmount,
            SurroundingMonsterAmount = PlayerConfig.Profile.Training.MinBerserkMonsterAmount,
            WhenTargetSpecificRartiyMonster = PlayerConfig.Profile.Training.BerserkOnMonsterRarity,
        };
    }

    public void Stop()
    {
        //Nothing to do
    }
}
