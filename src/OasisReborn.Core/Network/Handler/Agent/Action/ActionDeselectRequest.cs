#nullable disable warnings
﻿namespace OasisReborn.Core.Network.Handler.Agent.Action;

internal class ActionDeselectRequest : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x704B;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Server;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var entityId = packet.ReadUInt();

        if (
            session.Player.State.DialogState is { IsInDialog: true }
            && session.Player.State.DialogState.Npc != null
            && session.Player.State.DialogState.Npc.UniqueId == entityId
        )
            session.Player.State.DialogState.RequestedCloseNpcId = entityId;
    }
}
