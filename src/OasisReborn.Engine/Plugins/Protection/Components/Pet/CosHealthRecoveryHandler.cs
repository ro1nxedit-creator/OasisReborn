#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Cos;

namespace OasisReborn.Engine.Plugins.Protection.Components.Pet;

public class CosHealthRecoveryHandler
{

    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }
    /// <summary>
    ///     Initializes this instance.
    /// </summary>
    public void Initialize()
    {
        EventManager.SubscribeEvent("OnGrowthHealthUpdate", OnGrowthHealthUpdate);
        EventManager.SubscribeEvent("OnFellowHealthUpdate", OnFellowHealthUpdate);
        EventManager.SubscribeEvent("OnUpdateTransportHealth", OnUpdateTransportHealth);
        EventManager.SubscribeEvent("OnUpdateJobTransportHealth", OnUpdateJobTransportHealth);
    }

    /// <summary>
    ///     Cores the on pet health update.
    /// </summary>
    private void OnCosHealthUpdate(Cos cos)
    {
        var useHPPotions = PlayerConfig.Profile.Protection.UsePetHp;
        if (!useHPPotions)
            return;

        var minHp = PlayerConfig.Profile.Protection.MinPetHpPercent;

        if (cos == null)
            return;

        if ((cos.BadEffect & BadEffect.Zombie) == BadEffect.Zombie)
            return;

        var percent = 100.0 * cos.Health / cos.MaxHealth;
        if (percent < minHp)
            cos.UseHealthPotion();
    }

    /// <summary>
    ///     Cores the on pet health update.
    /// </summary>
    private void OnGrowthHealthUpdate()
    {
        OnCosHealthUpdate(Session.Player.Growth);
    }

    /// <summary>
    ///     Cores the on pet health update.
    /// </summary>
    private void OnFellowHealthUpdate()
    {
        OnCosHealthUpdate(Session.Player.Fellow);
    }

    /// <summary>
    ///     Cores the on pet health update.
    /// </summary>
    private void OnUpdateTransportHealth()
    {
        OnCosHealthUpdate(Session.Player.Transport);
    }

    /// <summary>
    ///     Cores the on pet health update.
    /// </summary>
    private void OnUpdateJobTransportHealth()
    {
        OnCosHealthUpdate(Session.Player.JobTransport);
    }
}
