#nullable disable warnings
using System;
using System.Collections.Generic;
using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Party;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.Engine.Plugins.Party.Bundle.PartyMatching.Objects;

namespace OasisReborn.Engine.Plugins.Party.Bundle.AutoParty;

internal class AutoPartyBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    /// <summary>
    ///     Last tick for checking party members
    /// </summary>
    private int _lastPartyListingCacheTick;

    /// <summary>
    ///     Last tick for checking party members
    /// </summary>
    private int _lastTick;

    /// <summary>
    ///     Party entiries cache
    /// </summary>
    private List<PartyEntry> _partyEntriesCache = new();

    /// <summary>
    ///     Initialize this instance
    /// </summary>
    public AutoPartyBundle()
    {
        EventManager.SubscribeEvent("OnTick", OnTick);
    }

    /// <summary>
    ///     Gets or sets the configuration.
    /// </summary>
    /// <value>
    ///     The configuration.
    /// </value>
    public AutoPartyConfig Config { get; set; }

    private void ApplyPartySettingsFromConfig()
    {
        if (!Session.Party.IsInParty)
            Session.Party.Settings = new PartySettings(
                Config.ExperienceAutoShare,
                Config.ItemAutoShare,
                Config.AllowInvitations
            );
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        Config = new AutoPartyConfig
        {
            PlayerList = PlayerConfig.Profile.Party.AutoPartyList,
            InviteAll = PlayerConfig.Profile.Party.InviteAll,
            AcceptAll = PlayerConfig.Profile.Party.AcceptAll,
            AcceptFromList = PlayerConfig.Profile.Party.AcceptFromListOnly,
            InviteFromList = PlayerConfig.Profile.Party.InviteFromListOnly,
            OnlyAtTrainingPlace = PlayerConfig.Profile.Party.AcceptOnlyAtTrainingPlace,
            ExperienceAutoShare = PlayerConfig.Profile.Party.ExpAutoShare,
            ItemAutoShare = PlayerConfig.Profile.Party.ItemAutoShare,
            AllowInvitations = PlayerConfig.Profile.Party.AllowInvitations,
            AcceptIfBotIsStopped = PlayerConfig.Profile.Party.AcceptIfBotStopped,
            LeaveIfMasterNot = PlayerConfig.Profile.Party.LeaveIfMasterNotPresent,
            LeaveIfMasterNotName = PlayerConfig.Profile.Party.MasterCharacterName,
            CenterPosition =
                (Kernel.Bot?.Botbase != null)
                    ? Kernel.Bot.Botbase.Area.Position
                    : (Session.Player?.Position ?? new Position(0, 0, 0)),
            AutoJoinByName = PlayerConfig.Profile.Party.AutoJoinByName,
            AutoJoinByTitle = PlayerConfig.Profile.Party.AutoJoinByTitle,
            AutoJoinByNameContent = PlayerConfig.Profile.Party.AutoJoinTargetName,
            AutoJoinByTitleContent = PlayerConfig.Profile.Party.AutoJoinTargetTitle,
            AlwaysFollowThePartyMaster = PlayerConfig.Profile.Party.AlwaysFollowPartyMaster,
        };

        ApplyPartySettingsFromConfig();
    }

    public void OnTick()
    {
        if (!Session.Ready)
            return;

        var elapsed = Kernel.TickCount - _lastTick;
        if (elapsed > 5000)
        {
            CheckForAutoPartyJoin();
            CheckForPlayers();

            _lastTick = Kernel.TickCount;
        }
    }

    /// <summary>
    ///     Checks for auto party join by condition
    /// </summary>
    private void CheckForAutoPartyJoin()
    {
        if (Session.Party.IsInParty || Config == null)
            return;

        if (!Config.AutoJoinByName && !Config.AutoJoinByTitle)
            return;

        var elapsed = Kernel.TickCount - _lastPartyListingCacheTick;

        // every one minute
        if (elapsed >= 60000)
        {
            var entries = new List<PartyEntry>(64);

            byte page = 0;
            while (true)
            {
                var currentPage = Container.PartyMatching.RequestPartyList(page);
                if (currentPage == null)
                    return;

                entries.AddRange(currentPage.Parties);

                if (currentPage.Page + 1 >= currentPage.PageCount)
                    break;

                page++;
            }

            _partyEntriesCache = entries;
            _lastPartyListingCacheTick = Kernel.TickCount;
        }

        if (Config.AutoJoinByName)
        {
            var partyEntry = _partyEntriesCache.Find(p => p.Leader == Config.AutoJoinByNameContent);
            if (partyEntry == null)
                return;

            if (Container.PartyMatching.Join(partyEntry.Id))
                return;
        }

        if (Config.AutoJoinByTitle)
        {
            var partyEntry = _partyEntriesCache.Find(p =>
                p.Title.Contains(Config.AutoJoinByTitleContent, StringComparison.CurrentCultureIgnoreCase)
            );
            if (partyEntry == null)
                return;

            Container.PartyMatching.Join(partyEntry.Id);
        }
    }

    /// <summary>
    ///     Checks for players that can be invited.
    /// </summary>
    public void CheckForPlayers()
    {
        if (Config == null)
            return;

        if (
            Session.Party.IsInParty
            && !Session.Party.IsLeader
            && Config.LeaveIfMasterNot
            && !string.IsNullOrWhiteSpace(Config.LeaveIfMasterNotName)
        )
            if (Config.LeaveIfMasterNotName != Session.Party.Leader.Name)
                Session.Party.Leave();

        ApplyPartySettingsFromConfig();

        if (!Session.Party.CanInvite || Session.Party.Settings == null)
            return;

        var limit = 8;
        if (!Session.Party.Settings.ExperienceAutoShare && !Session.Party.Settings.ItemAutoShare)
            limit = 4;

        if (Session.Party.Members?.Count > limit)
            return;

        if (Config.OnlyAtTrainingPlace && Session.Player.Movement.Source.DistanceTo(Config.CenterPosition) > 50)
            return;

        if (!Session.SpawnManager.TryGetEntities<SpawnedPlayer>(out var players))
            return;

        foreach (var player in players)
        {
            if (Session.Party.IsInParty && Session.Party.GetMemberByName(player.Name) != null)
                continue;

            if (Config.InviteAll)
            {
                Session.Party.Invite(player.UniqueId);
                continue;
            }

            if (Config.PlayerList.Contains(player.Name) && Config.InviteFromList)
                Session.Party.Invite(player.UniqueId);
        }
    }
}
