#nullable disable warnings
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Guild
{
    internal class GuildEntityUpdateResponse : IPacketHandler
    {
        public ushort Opcode => 0x30FF;

        public PacketDestination Destination => PacketDestination.Client;

        public void Invoke(Sessions.BotSession session, Packet packet)
        {
            uint entityId = packet.ReadUInt();
            packet.ReadUInt(); //guildId
            string guildName = packet.ReadString();
            packet.ReadString(); //grandName
            packet.ReadUInt(); //guild emblem
            packet.ReadUInt(); //unionId
            packet.ReadUInt(); //union emblem
            packet.ReadByte(); //isFriendly
            packet.ReadByte(); //memberSiegeAuthority

            if (session.SpawnManager.TryGetEntityIncludingMe(entityId, out SpawnedEntity entity))
                entity.GuildName = guildName;
        }
    }
}
