#nullable disable warnings
﻿using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

public class GlobalGatewayLoginAccepted : IPacketHandler
{
    public ushort Opcode => 0x2116;

    public PacketDestination Destination => PacketDestination.Client;

    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        var isAccepted = packet.ReadByte() != 2;
        if (isAccepted)
            AutoLogin.SendSecondaryPassword();
    }
}
