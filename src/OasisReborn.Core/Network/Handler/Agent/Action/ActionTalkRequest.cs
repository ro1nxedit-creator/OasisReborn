#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Core.Network.Handler.Agent.Action;

internal class ActionTalkRequest : IPacketHandler
{
    #region Methods

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var entityId = packet.ReadUInt();
        var option = (TalkOption)packet.ReadByte();

        session.Player.State.DialogState = new DialogState { Session = session, RequestedNpcId = entityId, TalkOption = option };

        EventManager.FireEvent("OnTalkRequest", entityId, option);
    }

    #endregion Methods

    #region Properties

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x7046;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Server;

    #endregion Properties
}
