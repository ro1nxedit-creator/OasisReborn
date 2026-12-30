#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Action;

internal class ActionDeselectResponse : IPacketHandler
{
    /// <summary>
    ///     B
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB04B;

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
        if (packet.ReadByte() != 1)
            return;

        if (
            session.Player.State.DialogState is { IsInDialog: true }
            && session.Player.State.DialogState.RequestedCloseNpcId != 0
        )
            session.Player.State.DialogState = null;

        //session.SelectedEntity = null;
        EventManager.FireEvent("OnDeselectEntity");
    }
}
