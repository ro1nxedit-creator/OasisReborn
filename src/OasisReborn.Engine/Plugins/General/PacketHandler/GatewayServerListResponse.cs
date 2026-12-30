#nullable disable warnings
﻿using System.Collections.Generic;
using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;
using Server = OasisReborn.Engine.Plugins.General.Models.Server;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

internal class GatewayServerListResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xA101;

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
    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        Serverlist.Servers = new List<Server>();

        while (packet.ReadByte() != 0)
        {
            packet.ReadByte();
            packet.ReadString();
        }

        while (packet.ReadByte() == 1)
        {
            var id = packet.ReadUShort();
            var serverName =
                session.ClientType == GameClientType.Turkey
                || session.ClientType == GameClientType.Global
                || session.ClientType == GameClientType.VTC_Game
                || session.ClientType == GameClientType.RuSro
                || session.ClientType == GameClientType.Korean
                || session.ClientType == GameClientType.Japanese
                || session.ClientType == GameClientType.Taiwan
                    ? packet.ReadUnicode()
                    : packet.ReadString();

            ushort currentCapacity = 0,
                maxCapacity = 0;

            byte status;

            if (session.ClientType < GameClientType.Chinese)
            {
                currentCapacity = packet.ReadUShort();
                maxCapacity = packet.ReadUShort();
                status = packet.ReadByte();
            }
            else
            {
                status = packet.ReadByte();
                packet.ReadByte();
            }

            // fix server names
            if (session.ClientType == GameClientType.Global)
                serverName = serverName.Remove(0, 1);

            if (session.ClientType == GameClientType.Chinese && serverName.EndsWith("#$C"))
                serverName = serverName.Remove(serverName.Length - 3);

            if (session.ClientType == GameClientType.VTC_Game)
                if (serverName.EndsWith("Thien_Kim"))
                    serverName = serverName.Remove(0, 3);

            var state =
                session.ClientType >= GameClientType.Chinese
                    ? $"{(ServerStatusModern)status}"
                    : $"{currentCapacity}/{maxCapacity}";

            Serverlist.Servers.Add(
                new Server
                {
                    Id = id,
                    Name = serverName,
                    CurrentCapacity = currentCapacity,
                    MaxCapacity = maxCapacity,
                    Status = session.ClientType >= GameClientType.Chinese ? status != 4 : status == 1,
                    State = state,
                }
            );

            if (session.ClientType == GameClientType.Vietnam)
                packet.ReadByte(); // FarmId

            Log.Notify($"Found server: {serverName} ({state})");
            EventManager.FireEvent("OnServerListUpdated");
        }

        AutoLogin.Handle();
    }

    private enum ServerStatusModern
    {
        Full,
        Crowded,
        Populate,
        Easy,
        Check,
    }
}
