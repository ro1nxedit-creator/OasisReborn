#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.Chat.Network;

internal class ChatResponseHook : IPacketHook
{
    public ushort Opcode => 0xB025;

    public PacketDestination Destination => PacketDestination.Client;

    public Packet ReplacePacket(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (!session.Clientless && Bundle.Chat.IgnoreChatResponsePacket)
        {
            Bundle.Chat.IgnoreChatResponsePacket = false;
            return null;
        }

        return packet;
    }
}
