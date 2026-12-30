#nullable disable warnings
﻿using System.Threading.Tasks;
using OasisReborn.Engine.Plugins.CommandCenter.Components;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.CommandCenter.Network.Handler;

internal class EmoticonRequest : IPacketHandler
{
    public ushort Opcode => 0x3091;

    public PacketDestination Destination => PacketDestination.Server;

    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (!PluginConfig.Enabled)
            return;

        var type = (EmoticonType)packet.ReadByte();
        var emoticon = Emoticons.GetEmoticonItemByType(type);
        var assignedCommand = PluginConfig.GetAssignedEmoteCommand(emoticon.Name);

        Task.Run(() =>
        {
            if (!session.CommandManager.Execute(assignedCommand))
                Log.Debug(
                    $"[Command center] Command execution of the command [{assignedCommand}] for emoticon [{emoticon.Name}] failed."
                );
        });
    }
}
