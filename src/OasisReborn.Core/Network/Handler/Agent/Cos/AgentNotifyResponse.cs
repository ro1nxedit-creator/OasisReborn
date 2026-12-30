#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Components.Scripting.Commands;

namespace OasisReborn.Core.Network.Handler.Agent
{
    internal class AgentNotifyResponse : IPacketHandler
    {
        public ushort Opcode => 0x300C;

        public PacketDestination Destination => PacketDestination.Client;

        public void Invoke(Sessions.BotSession session, Packet packet)
        {
            var noticeType = packet.ReadByte();
            if (session.ClientType > GameClientType.Thailand)
                packet.ReadByte();

            if (noticeType == 0x4 && session.ScriptManager.Running) //can't teleport while riding on vehicle
            {
                MoveScriptCommand.MustDismount = true;
            }
        }
    }
}
