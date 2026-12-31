#nullable disable warnings
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Party;

namespace OasisReborn.Engine.Plugins.Party
{
    public class PartyManager
    {
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

        public PartyManager()
        {
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            EventManager.SubscribeEvent("OnEnterGame", OnEnterGame);
            EventManager.SubscribeEvent("OnDeletePartyEntry", new Action<uint, bool>(HandleMatchingEntryDeleted));
            EventManager.SubscribeEvent("OnPartyMemberLeave", new Action<PartyMember>(HandlePartyMemberRemoved));
            EventManager.SubscribeEvent("OnPartyMemberBanned", new Action<PartyMember>(HandlePartyMemberRemoved));
            EventManager.SubscribeEvent("OnPartyDismiss", HandlePartyDismissed);
            EventManager.SubscribeEvent("OnAgentServerDisconnected", HandleAgentDisconnected);
        }

        private async void OnEnterGame()
        {
            await Task.Delay(5000);
            TryAutoReform();
        }

        private void HandlePartyMemberRemoved(PartyMember member)
        {
            var party = Session.Party;
            var memberCount = party?.Members?.Count;
            if (memberCount > 0 && memberCount < party.Settings.MaxMember)
                TryAutoReform();
        }

        private void HandlePartyDismissed()
        {
            Bundle.Container.PartyMatching?.ResetEntry(allowAutoReform: true);
        }

        private void HandleAgentDisconnected()
        {
            Bundle.Container.PartyMatching?.ResetEntry(allowAutoReform: false);
        }

        private void HandleMatchingEntryDeleted(uint _, bool allowAutoReform)
        {
            if (allowAutoReform)
                TryAutoReform();
        }

        private void TryAutoReform()
        {
            Bundle.Container.PartyMatching?.TryAutoReform();
        }

        public string[] GetBuffingGroups()
        {
            return PlayerConfig.Profile.Party.Buffing.Groups.ToArray();
        }

        public void SaveBuffingGroups(IEnumerable<string> buffs)
        {
            PlayerConfig.Profile.Party.Buffing.Groups.Clear();
            PlayerConfig.Profile.Party.Buffing.Groups.AddRange(buffs);
            PlayerConfig.Save();
        }

        public string GetBuffingMembers()
        {
            return PlayerConfig.Profile.Party.Buffing.Members;
        }

        public void SaveBuffingPartyMembers(string members)
        {
            PlayerConfig.Profile.Party.Buffing.Members = members;
            PlayerConfig.Save();

            EventManager.FireEvent("OnPartyBuffSettingsChanged");
        }

        public void SaveAutoPartyPlayerList(IEnumerable<string> players)
        {
            PlayerConfig.Profile.Party.AutoPartyList.Clear();
            PlayerConfig.Profile.Party.AutoPartyList.AddRange(players);
            PlayerConfig.Save();

            Bundle.Container.Refresh();
        }

        public void SaveCommandPlayersList(IEnumerable<string> players)
        {
            PlayerConfig.Profile.Party.CommandAllowedPlayers.Clear();
            PlayerConfig.Profile.Party.CommandAllowedPlayers.AddRange(players);
            PlayerConfig.Save();

            Bundle.Container.Refresh();
        }

        public string GetSelectedGroup()
        {
            return PlayerConfig.Profile.Party.Buffing.SelectedGroup;
        }

        public void LeaveParty()
        {
            Session.Party?.Leave();
        }

        public void SetPartyExpAutoShare(bool enabled)
        {
            PlayerConfig.Profile.Party.ExpAutoShare = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyItemAutoShare(bool enabled)
        {
            PlayerConfig.Profile.Party.ItemAutoShare = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAllowInvites(bool enabled)
        {
            PlayerConfig.Profile.Party.AllowInvitations = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoAcceptInvitesAll(bool enabled)
        {
            PlayerConfig.Profile.Party.AcceptAll = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoAcceptInvitesFromList(bool enabled)
        {
            PlayerConfig.Profile.Party.AcceptFromListOnly = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoInviteAll(bool enabled)
        {
            PlayerConfig.Profile.Party.InviteAll = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoInviteList(bool enabled)
        {
            PlayerConfig.Profile.Party.InviteFromListOnly = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoAcceptAtTrainingPlace(bool enabled)
        {
            PlayerConfig.Profile.Party.AcceptOnlyAtTrainingPlace = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoAcceptIfBotStopped(bool enabled)
        {
            PlayerConfig.Profile.Party.AcceptIfBotStopped = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoLeaveIfMasterNot(bool enabled)
        {
            PlayerConfig.Profile.Party.LeaveIfMasterNotPresent = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoLeaveMaster(string masterName)
        {
            PlayerConfig.Profile.Party.MasterCharacterName = masterName;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyCommandListenFromMaster(bool enabled)
        {
            PlayerConfig.Profile.Party.ListenCommandsFromMaster = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyCommandListenFromList(bool enabled)
        {
            PlayerConfig.Profile.Party.ListenCommandsOnlyFromList = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetFollowMaster(bool enabled)
        {
            PlayerConfig.Profile.Party.AlwaysFollowPartyMaster = enabled;
            PlayerConfig.Save();

            Bundle.Container.Refresh();
        }

        public void SetPartyAutoJoinByName(bool enabled)
        {
            PlayerConfig.Profile.Party.AutoJoinByName = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoJoinByTitle(bool enabled)
        {
            PlayerConfig.Profile.Party.AutoJoinByTitle = enabled;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoJoinName(string name)
        {
            PlayerConfig.Profile.Party.AutoJoinTargetName = name;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void SetPartyAutoJoinTitle(string title)
        {
            PlayerConfig.Profile.Party.AutoJoinTargetTitle = title;
            PlayerConfig.Save();
            Bundle.Container.AutoParty.Refresh();
        }

        public void BanishMemberFromParty(string memberName)
        {
            if (Session.Party.IsLeader)
                Session.Party.GetMemberByName(memberName)?.Banish();
        }

        public void DeletePartyMatchingEntry()
        {
            if (!Session.Ready)
                return;
            Bundle.Container.PartyMatching.Config.AutoReform = false;
            PlayerConfig.Save();
            Bundle.Container.PartyMatching.Delete();
        }
    }
}
