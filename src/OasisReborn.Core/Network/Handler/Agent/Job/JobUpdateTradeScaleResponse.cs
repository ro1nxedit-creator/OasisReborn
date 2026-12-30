#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Job;

namespace OasisReborn.Core.Network.Handler.Agent.Job;

internal class JobUpdateTradeScaleResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x30E8;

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
        if (session.Player.TradeInfo == null)
            session.Player.TradeInfo = new TradeInfo();

        session.Player.TradeInfo.Scale = packet.ReadByte();

        Log.Notify($"[Job] Difficulty set to level {session.Player.TradeInfo.Scale}");

        EventManager.FireEvent("OnJobScaleUpdate");
    }
}
