#nullable disable warnings
﻿using OasisReborn.Engine.Plugins.CommandCenter.Components;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Extensions;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.CommandCenter.Network.Hook;

internal class ChatRequestHook : IPacketHook
{
    public ushort Opcode => 0x7025;

    public PacketDestination Destination => PacketDestination.Server;

    public Packet ReplacePacket(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (!PluginConfig.Enabled)
            return packet;

        var type = (ChatType)packet.ReadByte();
        if (type == ChatType.Private)
            return packet;

        packet.ReadByte(); // chatIndex

        if (session.ClientType > GameClientType.Vietnam)
            packet.ReadByte(); // has linking

        if (session.ClientType >= GameClientType.Chinese_Old)
            packet.ReadByte();

        var message = packet.ReadConditonalString();
        if (!message.StartsWith("\\"))
            return packet;

        var commandName = message.Split('\\')[1];

        session.CommandManager.Execute(commandName);

        return null;
    }
}
