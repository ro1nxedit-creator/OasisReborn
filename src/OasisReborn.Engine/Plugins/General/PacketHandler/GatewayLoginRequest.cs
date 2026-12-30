#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

internal class GatewayLoginRequest : IPacketHandler
{
    /// <summary>
    ///     Gets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x6102;

    /// <summary>
    ///     Gets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Server;

    /// <summary>
    ///     Replaces the packet and returns a new packet.
    /// </summary>
    /// <param name="packet"></param>
    /// <returns></returns>
    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        packet.ReadByte(); // locale
        packet.ReadString(); //username
        packet.ReadString(); //password

        if (
            (packet.Opcode == 0x610A && session.ClientType == GameClientType.Turkey)
            || session.ClientType == GameClientType.VTC_Game
            || session.ClientType == GameClientType.RuSro
            || session.ClientType == GameClientType.Japanese
            || session.ClientType == GameClientType.Taiwan
        )
            session.MacAddress = packet.ReadBytes(6); //reassigned in case of manual login when auto is enabled

        var shardId = packet.ReadUShort();

        if (session.ClientType == GameClientType.Chinese)
        {
            if (packet.Remaining >= 8)
            {
                packet.ReadUInt(); // verify_result
                var ticketLength = packet.ReadUInt();

                if (ticketLength <= packet.Remaining)
                    packet.ReadBytes((int)ticketLength); // ticket
            }
        }
        else if (session.ClientType >= GameClientType.Chinese)
            packet.ReadByte(); // channel

        Serverlist.SetJoining(shardId);
    }
}
