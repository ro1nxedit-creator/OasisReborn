#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Protection.Components.Town;

public class AmmunitionHandler : AbstractTownHandler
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
        EventManager.SubscribeEvent("OnUpdateAmmunition", OnUpdateAmmunition);
        EventManager.SubscribeEvent("OnStartBot", OnStartBot);
    }

    private void OnStartBot()
    {
        CheckForAmmunition();
    }

    /// <summary>
    ///     Cores the on update ammunition.
    /// </summary>
    private void OnUpdateAmmunition()
    {
        if (Kernel.Bot.Running)
            CheckForAmmunition();
    }

    private void CheckForAmmunition()
    {
        if (!PlayerConfig.Profile.Protection.CheckNoArrows)
            return;

        var currentAmmunition = Session.Player.GetAmmunitionAmount(true);
        if (currentAmmunition == -1 || currentAmmunition > 10)
            return;

        if (PlayerInTownScriptRegion())
            return;

        Log.WarnLang("ReturnToTownNoAmmo");
        Session.Player.UseReturnScroll();
    }
}
