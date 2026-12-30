#nullable disable warnings
﻿using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General.PacketHandler
{
    internal class GatewayLoginRequestHook : IPacketHook
    {
        public ushort Opcode => 0x610A;

        public PacketDestination Destination => PacketDestination.Server;

        public Packet ReplacePacket(OasisReborn.Core.Sessions.BotSession session, Packet packet)
        {
            AutoLogin.Cts?.Cancel();
            return packet;
        }
    }
}
