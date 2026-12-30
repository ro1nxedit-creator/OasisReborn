#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Event;
using OasisReborn.Core.Extensions;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects.Party;

namespace OasisReborn.Engine.Plugins.Party.Bundle.PartyMatching.Network;

internal class PartyMatchingFormResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>The opcode.</value>
    public ushort Opcode => 0xB069;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>The destination.</value>
    /// <exception cref="System.NotImplementedException"></exception>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (packet.ReadByte() != 0x01)
            return;

        var id = packet.ReadUInt();
        packet.ReadUInt();

        session.Party.Settings = PartySettings.FromType(packet.ReadByte());
        Container.PartyMatching.Config.Purpose = (PartyPurpose)packet.ReadByte();
        Container.PartyMatching.Config.LevelFrom = packet.ReadByte();
        Container.PartyMatching.Config.LevelTo = packet.ReadByte();
        Container.PartyMatching.Config.Title = packet.ReadConditonalString();

        Container.PartyMatching.SetCreatedEntry(id);
        EventManager.FireEvent("OnCreatePartyEntry");
    }
}
