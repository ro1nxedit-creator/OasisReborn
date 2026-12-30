#nullable disable warnings
﻿namespace OasisReborn.Core.Network.Handler.Agent.Alchemy;

internal class ElixirFuseRequestHandler : IPacketHandler
{
    public ushort Opcode => 0x7150;

    public PacketDestination Destination => PacketDestination.Server;

    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        GenericAlchemyRequestHandler.Invoke(session, packet);
    }
}
