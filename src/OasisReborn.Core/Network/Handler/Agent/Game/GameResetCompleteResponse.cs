#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent;

internal class GameResetRequest : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x34B5;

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
        session.Ready = false;
        Log.Debug("Game client is loading...");

        if (session.Clientless)
        {
            Packet gameResetResponse = new Packet(0x34B6);
            session.Packets.SendPacket(gameResetResponse, PacketDestination.Server);
        }

        if (session.Player.Teleportation == null)
            return;

        session.Player.Teleportation.IsTeleporting = true;
        session.Player.State.DialogState = null;

        EventManager.FireEvent("OnTeleportStart");
    }
}
