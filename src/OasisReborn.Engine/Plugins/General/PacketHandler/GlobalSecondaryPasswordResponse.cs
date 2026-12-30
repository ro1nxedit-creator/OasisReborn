#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

public class GlobalSecondaryPasswordResponse : IPacketHandler
{
    public ushort Opcode => 0xA117;

    public PacketDestination Destination => PacketDestination.Client;

    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        var type = packet.ReadByte();
        if (type != 4)
            return;

        var result = packet.ReadByte();
        if (result == 1)
        {
            Log.NotifyLang("SecondaryPwSuccess");
            return;
        }

        var errorCode = packet.ReadByte();
        switch (errorCode)
        {
            case 1:
                Log.NotifyLang("SecondaryPwWrong");
                break;
        }
    }
}
