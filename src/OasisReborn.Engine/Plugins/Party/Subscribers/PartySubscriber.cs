#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Engine.Plugins.Party.Bundle;

namespace OasisReborn.Engine.Plugins.Party.Subscribers;

internal class PartySubscriber
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    /// <summary>
    ///     Gets the subscribed events.
    /// </summary>
    /// <returns></returns>
    public static void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnPartyRequest", OnPartyRequest);
        EventManager.SubscribeEvent("OnLoadCharacter", Container.Refresh);
    }

    /// <summary>
    ///     Checks the request.
    /// </summary>
    /// <returns></returns>
    private static bool CheckRequest()
    {
        //Check for the pending request
        if (!Session.Party.HasPendingRequest)
            return false;

        Log.NotifyLang("PartyPlayerInvite", Session.AcceptanceRequest.Player.Name);

        //Check if we are near the training place
        if (
            Container.AutoParty.Config.OnlyAtTrainingPlace
            && Session.Player.Movement.Source.DistanceTo(Container.AutoParty.Config.CenterPosition) > 50
        )
            return false;

        //Check if the inviting player matches out party list
        if (
            Container.AutoParty.Config.AcceptFromList
            && Container.AutoParty.Config.PlayerList.Contains(Session.AcceptanceRequest.Player.Name)
        )
            return true;

        return Container.AutoParty.Config.AcceptAll;
    }

    /// <summary>
    ///     Will be fired when the player is being invited to a party
    /// </summary>
    private static void OnPartyRequest()
    {
        if (!Kernel.Bot.Running && !Container.AutoParty.Config.AcceptIfBotIsStopped)
            return;

        if (CheckRequest())
            Session.AcceptanceRequest.Accept();
        else
            Session.AcceptanceRequest.Refuse();
    }
}
