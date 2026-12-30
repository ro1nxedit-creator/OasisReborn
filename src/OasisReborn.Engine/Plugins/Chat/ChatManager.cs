#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Chat
{
    public class ChatManager
    {
        string lastWhisper;

        public ChatManager()
        {
            SubscribeEvents();
        }

        public static void Send(ChatType type, string message, string receiver = null)
        {
            if (type == ChatType.Global)
                Bundle.Chat.SendGlobalChatPacket(message);
            else
                Bundle.Chat.SendChatPacket(type, message, receiver);

            if (type == ChatType.Private)
            {
                PlayerConfig.Profile.LastWhisper = receiver;
                PlayerConfig.Save();
            }
        }

        private void SubscribeEvents()
        {
            EventManager.SubscribeEvent("OnEnterGame", OnEnterGame);
        }

        private void OnEnterGame()
        {
            lastWhisper = PlayerConfig.Profile.LastWhisper;
        }
    }
}
