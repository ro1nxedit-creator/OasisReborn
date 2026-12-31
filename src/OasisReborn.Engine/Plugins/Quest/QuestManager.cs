#nullable disable warnings
﻿using OasisReborn.Core;

namespace OasisReborn.Engine.Plugins.Quest
{
    public class QuestManager
    {
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

        public void AbandonQuest(uint questId)
        {
            if (Session.Player == null || Session.Player.QuestLog == null)
                return;

            if (Session.Player.QuestLog.ActiveQuests.TryGetValue(questId, out var activeQuest))
            {
                Session.Player.QuestLog.AbandonQuest(questId);
            }
        }
    }
}
