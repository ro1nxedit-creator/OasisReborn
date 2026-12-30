#nullable disable warnings
﻿using System;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityGroupSpawnEndResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3018;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        packet = session.SpawnInfo.Packet;
        packet.Lock();

        for (var i = 0UL; i < session.SpawnInfo.Amount; i++)
            try
            {
                switch (session.SpawnInfo.Type)
                {
                    case 0x01: //Spawn

                        session.SpawnManager.Parse(packet, true);

                        break;

                    case 0x02: //Despawn
                        var uniqueId = packet.ReadUInt();
                        session.SpawnManager.TryRemove(uniqueId, out var removedEntity);
                        EventManager.FireEvent("OnDespawnEntity", removedEntity);
                        break;
                }
            }
            catch (Exception)
            {
                Log.Debug($"Spawn parse failed at index {i}!");
                break;
            }

        session.SpawnInfo = null; //release some resources!
    }
}
