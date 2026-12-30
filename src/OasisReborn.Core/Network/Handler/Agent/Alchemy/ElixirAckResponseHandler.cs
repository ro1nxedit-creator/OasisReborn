#nullable disable warnings
﻿using OasisReborn.Core.Client.ReferenceObjects;

namespace OasisReborn.Core.Network.Handler.Agent.Alchemy;

internal class ElixirAckResponseHandler : IPacketHandler
{
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        GenericAlchemyAckResponse.Invoke(session, packet, AlchemyType.Elixir);
    }

    #region Properties

    public ushort Opcode => 0xB150;

    public PacketDestination Destination => PacketDestination.Client;

    #endregion Properties
}
