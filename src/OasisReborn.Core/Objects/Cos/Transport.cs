#nullable disable warnings
﻿using OasisReborn.Core.Network;

namespace OasisReborn.Core.Objects.Cos;

public class Transport : Cos
{
    /// <summary>
    ///     Dismounts this instance.
    /// </summary>
    public override bool Dismount()
    {
        var packet = new Packet(0x70CB);
        packet.WriteByte(0);
        packet.WriteUInt(UniqueId);

        Session.Packets.SendPacket(packet, PacketDestination.Server);

        return base.Dismount();
    }
}
