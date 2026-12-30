#nullable disable warnings
﻿using OasisReborn.Core.Components;

namespace OasisReborn.Core.Network.Hooks.Agent.Action;

internal class ActionTalkResponseHook : IPacketHook
{
    /// <summary>
    ///     Gets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB046;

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
        //if (Kernel.Bot.Running || session.ShoppingManager.Running)
        //    return null;

        return packet;
    }
}
