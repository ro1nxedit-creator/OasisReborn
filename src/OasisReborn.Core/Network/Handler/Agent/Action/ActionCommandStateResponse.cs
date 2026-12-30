#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent.Action;

internal class ActionCommandStateResponse : IPacketHandler
{
    /// <summary>
    ///     Invokes the specified packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var state = packet.ReadByte();
        var recurring = packet.ReadByte();
        if (recurring == 0)
        {
            session.Player.InAction = false;
            Log.Debug("Player has exited in action!");
            EventManager.FireEvent("OnPlayerExitAction");
        }
        else
        {
            session.Player.InAction = true;
            Log.Debug("Player has entered in action!");
            EventManager.FireEvent("OnPlayerInAction");
        }
        /*
        switch (state)
        {
            case 0x01:
                session.Player.InAction = true;
                EventManager.FireEvent("OnPlayerInAction");
                break;

            case 0x02:
                session.Player.InAction = recurring != 0;

                EventManager.FireEvent("OnPlayerExitAction");
                break;
        }*/
    }

    #region Properites

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB074;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    #endregion Properites
}
