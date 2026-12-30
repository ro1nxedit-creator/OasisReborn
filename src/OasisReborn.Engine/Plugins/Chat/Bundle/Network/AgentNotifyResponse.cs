#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.Chat.Network;

internal class AgentNotifyResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x300C;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        var noticeType = packet.ReadByte();
        if (session.ClientType > GameClientType.Thailand)
            packet.ReadByte();

        switch (noticeType)
        {
            //[%s] has appeared
            case 0x5:
                var refObjId = packet.ReadUInt();
                if (!session.ReferenceManager.CharacterData.TryGetValue(refObjId, out var obj))
                    return;

                string realName = obj.GetRealName();

                ChatViewSink.View.WriteUnique(LanguageManager.GetLang("UniqueAppeared", realName));

                break;

            //[%s] has disappeared or killed
            case 0x6:

                refObjId = packet.ReadUInt();
                if (!session.ReferenceManager.CharacterData.TryGetValue(refObjId, out obj))
                    return;

                var characterName = packet.ReadString();

                // If name equals "???" then "[%s] has disappeared." is displayed.
                if (characterName == "???")
                {
                    ChatViewSink.View.WriteUnique($"{obj.GetRealName()} has disappeared.");
                    return;
                }

                ChatViewSink.View.WriteUnique(
                    LanguageManager.GetLang("UniqueKilled", characterName, obj.GetRealName())
                );

                break;
        }
    }
}
