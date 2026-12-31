#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Party;

namespace OasisReborn.Core.Network.Handler.Agent.Party;

internal class PartyInviteResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3080;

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
        session.AcceptanceRequest = AcceptanceRequest.FromPacket(packet, session);

        switch (session.AcceptanceRequest.Type)
        {
            case InviteRequestType.Party1:
            case InviteRequestType.Party2:

                session.AcceptanceRequest.Settings = PartySettings.FromType(packet.ReadByte());

                if (session.Party.HasPendingRequest)
                    EventManager.FireEvent("OnPartyRequest");

                break;

            case InviteRequestType.Resurrection1:
            case InviteRequestType.Resurrection2:
                EventManager.FireEvent("OnResurrectionRequest");
                break;
        }
    }
}
