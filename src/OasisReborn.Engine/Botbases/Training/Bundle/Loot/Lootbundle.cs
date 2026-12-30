#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Engine.Training.Bundle.Loot;

internal class LootBundle : IBundle
{
    /// <summary>
    ///     Gets the configuration.
    /// </summary>
    /// <value>
    ///     The configuration.
    /// </value>
    public LootConfig Config { get; private set; }

    /// <summary>
    ///     Invokes this instance.
    /// </summary>
    public void Invoke()
    {
        if (Bundles.Loot.Config.DontPickupWhileBotting)
            return;

        //If we use the ability pet, we can attack during the work of the Pickup manager
        if (Config.UseAbilityPet && Game.Player.HasActiveAbilityPet && !Game.PickupManager.RunningAbilityPetPickup)
            Game.PickupManager.RunAbilityPet(Container.Bot.Area.Position, Container.Bot.Area.Radius);

        if ((Bundles.Loot.Config.DontPickupInBerzerk && Game.Player.Berzerking) || Game.ScriptManager.Running)
            return;

        //Don't pickup if a mob is selected
        if (Game.SelectedEntity is SpawnedMonster monster && monster.State.LifeState == LifeState.Alive)
            return;

        Game.PickupManager.RunPlayer(Game.Player.Position, Container.Bot.Area.Position, Container.Bot.Area.Radius);
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        Config = new LootConfig
        {
            UseAbilityPet = PlayerConfig.Profile.Pickup.UseAbilityPet,
            DontPickupWhileBotting = !PlayerConfig.Profile.Pickup.PickupWhileBotting,
            DontPickupInBerzerk = !PlayerConfig.Profile.Pickup.PickupInBerzerk,
        };
    }

    public void Stop()
    {
        Game.PickupManager.Stop();
    }
}
