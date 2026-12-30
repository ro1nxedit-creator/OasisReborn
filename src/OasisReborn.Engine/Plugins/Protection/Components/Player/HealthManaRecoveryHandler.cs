#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Player;

public class HealthManaRecoveryHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    /// <summary>
    ///     Initialize the <see cref="HealthRecoveryHandler" />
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
        EventManager.SubscribeEvent("OnTick", OnTick);
    }

    /// <summary>
    ///     Cores the on player HP update.
    /// </summary>
    /// <exception cref="System.NotImplementedException"></exception>
    private void OnUpdateHP()
    {
        var autoHealth = PlayerConfig.Profile.Protection.UseHpPotions;
        if (!autoHealth)
            return;

        if ((Session.Player.BadEffect & BadEffect.Zombie) == BadEffect.Zombie)
            return;

        var minHealth = PlayerConfig.Profile.Protection.MinHpPotionPercent;

        var healthPercent = 100.0 * Session.Player.Health / Session.Player.MaximumHealth;
        if (healthPercent <= minHealth)
            Session.Player.UseHealthPotion();
    }

    /// <summary>
    ///     Cores the on player MP update.
    /// </summary>
    /// <exception cref="System.NotImplementedException"></exception>
    private void OnUpdateMP()
    {
        var autoMana = PlayerConfig.Profile.Protection.UseMpPotions;
        if (!autoMana)
            return;

        var minMana = PlayerConfig.Profile.Protection.MinMpPotionPercent;

        var manaPercent = 100.0 * Session.Player.Mana / Session.Player.MaximumMana;
        if (manaPercent <= minMana)
            Session.Player.UseManaPotion();
    }

    /// <summary>
    ///     On tick
    /// </summary>
    private void OnTick()
    {
        OnUpdateHP();
        OnUpdateMP();
    }
}
