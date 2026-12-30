#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.Party.Bundle.PartyMatching.Network;

public class PartyMatchingDeleteResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>The destination.</value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>The opcode.</value>
    public ushort Opcode => 0xB06B;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (packet.ReadByte() != 0x01)
            return;

        Log.NotifyLang("PartyEntryRemoved");

        Container.PartyMatching?.ResetEntry(allowAutoReform: true);
    }
}
