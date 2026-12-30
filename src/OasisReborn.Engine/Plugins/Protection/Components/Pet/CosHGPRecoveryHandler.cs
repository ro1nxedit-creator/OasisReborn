#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Protection.Components.Pet;

public class CosHGPRecoveryHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    /// <summary>
    ///     Initiliazes this instance.
    /// </summary>
    public void Initiliaze()
    {
        SubscribeEvents();
    }

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    private void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnGrowthHungerUpdate", OnGrowthHungerUpdate);
        EventManager.SubscribeEvent("OnFellowSatietyUpdate", OnFellowSatietyUpdate);
    }

    /// <summary>
    ///     <inheritdoc />
    /// </summary>
    private void OnGrowthHungerUpdate()
    {
        if (Session.Player.Growth == null)
            return;

        var use = PlayerConfig.Profile.Protection.UsePetHgp;
        if (!use)
            return;

        var min = PlayerConfig.Profile.Protection.MinPetHgpPercent;

        var percent = 100.0 * Session.Player.Growth.CurrentHungerPoints / Session.Player.Growth.MaxHungerPoints;
        if (percent < min)
            Session.Player.Growth.UseHungerPotion();
    }

    /// <summary>
    ///     <inheritdoc />
    /// </summary>
    private void OnFellowSatietyUpdate()
    {
        if (Session.Player.Fellow == null)
            return;

        var use = PlayerConfig.Profile.Protection.UsePetHgp;
        if (!use)
            return;

        var min = PlayerConfig.Profile.Protection.MinPetHgpPercent;

        var percent = 100.0 * Session.Player.Fellow.Satiety / 36000;
        if (percent < min)
            Session.Player.Fellow.UseSatietyPotion();
    }
}
