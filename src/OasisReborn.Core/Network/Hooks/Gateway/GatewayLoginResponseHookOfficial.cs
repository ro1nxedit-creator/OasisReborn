#nullable disable warnings
﻿namespace OasisReborn.Core.Network.Hooks;

internal class GatewayLoginResponseHookOfficial : IPacketHook
{

    private Sessions.BotSession _session;
    /// <summary>
    ///     Gets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xA10A;

    /// <summary>
    ///     Gets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Replaces the packet and returns a new packet.
    /// </summary>
    /// <param name="packet"></param>
    /// <returns></returns>
    public Packet ReplacePacket(Sessions.BotSession session, Packet packet)
    {
        _session = session;
        return new GatewayLoginResponseHook().ReplacePacket(session, packet);
    }
}
