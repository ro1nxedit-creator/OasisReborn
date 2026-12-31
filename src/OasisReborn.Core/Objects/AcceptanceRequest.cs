#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects.Party;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Objects;

public class AcceptanceRequest
{
    /// <summary>The session this request belongs to.</summary>
    public Sessions.BotSession Session { get; internal set; }

    /// <summary>
    ///     Gets or sets the player unique identifier.
    /// </summary>
    public uint PlayerUniqueId;

    /// <summary>
    ///     The settings [note:just need for party request]
    /// </summary>
    public PartySettings Settings;

    /// <summary>
    ///     Gets or sets the Acceptance Request type.
    /// </summary>
    public InviteRequestType Type;

    /// <summary>
    ///     Gets the player.
    /// </summary>
    /// <value>
    ///     The player.
    /// </value>
    public SpawnedPlayer Player => Session.SpawnManager.GetEntity<SpawnedPlayer>(PlayerUniqueId);

    /// <summary>
    ///     Accepts this party request
    /// </summary>
    public void Accept()
    {
        var packet = new Packet(0x3080);
        packet.WriteByte(1);
        packet.WriteByte(1);

        Session.Packets.SendPacket(packet, PacketDestination.Server);
    }

    /// <summary>
    ///     Refuses this party request.
    /// </summary>
    public void Refuse()
    {
        var packet = new Packet(0x3080);

        switch (Type)
        {
            case InviteRequestType.Party1:
            case InviteRequestType.Party2:
                packet.WriteByte(2);
                packet.WriteUShort(11276);
                break;

            case InviteRequestType.Resurrection1:
            case InviteRequestType.Resurrection2:
                packet.WriteByte(1);
                packet.WriteByte(2);
                break;
        }

        Session.Packets.SendPacket(packet, PacketDestination.Server);
    }

    /// <summary>
    ///     Creates a new Acceptance from a packet
    /// </summary>
    /// <param name="packet">The packet.</param>
    /// <returns>Created <seealso cref="AcceptanceRequest" /></returns>
    public static AcceptanceRequest FromPacket(Packet packet, Sessions.BotSession session = null)
    {
        return new AcceptanceRequest
        {
            Session = session,
            Type = (InviteRequestType)packet.ReadByte(),
            PlayerUniqueId = packet.ReadUInt(),
        };
    }
}
