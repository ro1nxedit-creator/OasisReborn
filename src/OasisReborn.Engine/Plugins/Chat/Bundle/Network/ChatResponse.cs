#nullable disable warnings
﻿using System.Collections.Generic;
using System.Numerics;
using System.Text.RegularExpressions;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Extensions;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Engine.Plugins.Chat.Network;

internal class ChatResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3026;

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
        var type = (ChatType)packet.ReadByte();

        var message = string.Empty;

        switch (type)
        {
            case ChatType.All:
            case ChatType.AllGM:
                var senderId = packet.ReadUInt();
                message = packet.ReadConditonalString();

                message = ReadChatWithLinkedItems(message);

                if (senderId != session.Player.UniqueId)
                {
                    if (!session.SpawnManager.TryGetEntity<SpawnedPlayer>(senderId, out var player))
                        return;
                    EventManager.FireEvent("OnMessageReceived", message, player.Name, ChatType.All);
                }
                else
                {
                    EventManager.FireEvent("OnMessageReceived", message, session.Player.Name, ChatType.All);
                }

                break;

            case ChatType.Notice:

                message = packet.ReadConditonalString();

                message = ReadChatWithLinkedItems(message);

                ChatViewSink.View.AppendMessage(message, "Notice", type);
                EventManager.FireEvent("OnMessageReceived", message, "Notice", type);
                break;

            case ChatType.Npc:
                //TODO: get npc by guid
                break;

            default:
                var sender = packet.ReadString();
                message = packet.ReadConditonalString();

                message = ReadChatWithLinkedItems(message);

                ChatViewSink.View.AppendMessage(message, sender, type);
                EventManager.FireEvent("OnMessageReceived", message, sender, type);
                break;
        }
    }

    public static string ReadChatWithLinkedItems(string message)
    {
        const string pattern = "\u0002(.*?)\u0003";

        return Regex.Replace(message, pattern, match =>
        {
            string rawValue = match.Groups[1].Value;

            if (ulong.TryParse(rawValue, out ulong uid))
            {
                if (Bundle.Chat.LinkedItems.TryGetValue(uid, out var data) && data.itemName != null)
                {
                    bool hasSpaceBefore = match.Index > 0 && char.IsWhiteSpace(message[match.Index - 1]);

                    int endOfMatch = match.Index + match.Length;
                    bool hasSpaceAfter = endOfMatch < message.Length && char.IsWhiteSpace(message[endOfMatch]);

                    string leftPadding = hasSpaceBefore ? "" : " ";
                    string rightPadding = hasSpaceAfter ? "" : " ";

                    string displayName = data.amount > 1 ? $"{data.itemName} [{data.amount}]" : data.itemName;

                    return $"{leftPadding}< {displayName} >{rightPadding}";
                }
            }
            return match.Value;
        });
    }
}
