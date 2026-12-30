#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Action;

internal class ActionTalkResponse : IPacketHandler
{
    #region Methods

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var result = packet.ReadByte();

        if (session.Player.State.DialogState == null || result != 1)
            return;

        var talkOption = (TalkOption)packet.ReadByte();

        session.Player.State.DialogState.Npc = session.SpawnManager.GetEntity<SpawnedNpc>(
            session.Player.State.DialogState.RequestedNpcId
        );
        session.Player.State.DialogState.TalkOption = talkOption;

        if (talkOption == TalkOption.Trade)
            session.Player.State.DialogState.IsSpecialityTime = packet.ReadBool();

        session.SelectedEntity = session.Player.State.DialogState.Npc;

        EventManager.FireEvent("OnSelectEntity", session.SelectedEntity);
        EventManager.FireEvent("OnTalkToNpc", session.Player.State.DialogState.RequestedNpcId);
    }

    #endregion Methods

    #region Properties

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB046;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    #endregion Properties
}
