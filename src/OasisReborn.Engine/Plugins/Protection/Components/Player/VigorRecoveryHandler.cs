#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Protection.Components.Player;

internal class VigorRecoveryHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    /// <summary>
    ///     Initialize the <see cref="VigorRecoveryHandler" />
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
        EventManager.SubscribeEvent("OnUpdateHPMP", OnUpdateHPMP);
    }

    /// <summary>
    ///     Cores the on player HPMP update.
    /// </summary>
    /// <exception cref="System.NotImplementedException"></exception>
    private void OnUpdateHPMP()
    {
        if ((Session.Player.BadEffect & BadEffect.Zombie) == BadEffect.Zombie)
            return;

        var useManaPotion = PlayerConfig.Profile.Protection.UseVigorMp;
        if (useManaPotion)
        {
            var minMana = PlayerConfig.Profile.Protection.MinPlayerMpVigorPercent;

            var manaPercent = 100.0 * Session.Player.Mana / Session.Player.MaximumMana;
            if (manaPercent <= minMana && Session.Player.UseVigorPotion())
                return;
        }

        var useHealthPotion = PlayerConfig.Profile.Protection.UseVigorHp;
        if (!useHealthPotion)
            return;

        var minHealth = PlayerConfig.Profile.Protection.MinPlayerHpVigorPercent;

        var healthPercent = 100.0 * Session.Player.Health / Session.Player.MaximumHealth;
        if (healthPercent <= minHealth)
            Session.Player.UseVigorPotion();
    }
}
