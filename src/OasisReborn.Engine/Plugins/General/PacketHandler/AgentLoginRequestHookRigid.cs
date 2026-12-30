#nullable disable warnings
﻿using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

internal class AgentLoginRequestHookRigid : IPacketHook
{
    /// <summary>
    ///     Gets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x6118;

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
    public Packet ReplacePacket(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        return new AgentLoginRequestHook().ReplacePacket(session, packet);
    }
}
