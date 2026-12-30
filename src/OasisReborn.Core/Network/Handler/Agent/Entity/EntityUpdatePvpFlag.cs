#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Entity
{
    public class EntityUpdatePvpFlag : IPacketHandler
    {
        public ushort Opcode => 0xB516;

        public PacketDestination Destination => PacketDestination.Client;

        public void Invoke(Sessions.BotSession session, Packet packet)
        {
            if (!packet.ReadBool())
                return;

            var uniqueId = packet.ReadUInt();
            var flag = (PvpFlag)packet.ReadByte();

            if (session.Player.UniqueId == uniqueId)
            {
                var oldFlag = session.Player.PvpFlag;
                session.Player.PvpFlag = flag;
                Log.Notify($"Player pvp status updated from {oldFlag} to {flag}");
                return;
            }

            var entity = session.SpawnManager.GetEntity<SpawnedPlayer>(uniqueId);
            if (entity == null)
                return;

            var oldPvpFlag = entity.PvpCape;
            entity.PvpCape = flag;

            Log.Notify($"[{entity.Name}] pvp status updated from {oldPvpFlag} to {flag}");
        }
    }
}
