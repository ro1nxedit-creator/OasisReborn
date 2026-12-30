#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Network;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

public class GatewayPatchResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xA100;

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
        if (packet.ReadByte() == 0x01)
        {
            Log.NotifyLang("NoPatchRequired");

            if (session.Clientless)
                ClientlessManager.RequestServerList();
        }
        else
        {
            var flag = packet.ReadByte(); //Error code;

            if (flag == 2)
            {
                packet.ReadString(); //DLServer IP
                packet.ReadUShort(); //DLServer Port
                var version = packet.ReadInt();
                Log.WarnLang("ClientUpdateWarn", session.ReferenceManager.VersionInfo.Version, version);
            }

            var title = string.Empty;
            var message = string.Empty;

            switch (flag)
            {
                case 2:

                    title = LanguageManager.GetLang("PatchMsgBoxTitle2");
                    message = LanguageManager.GetLang("PatchMsgBoxContent2");
                    Log.Error($"{title}: {message}");

                    break;

                case 1:

                    title = LanguageManager.GetLang("PatchMsgBoxTitle1");
                    message = LanguageManager.GetLang("PatchMsgBoxContent1");

                    Log.Error($"{title}: {message}");
                    break;

                default:

                    title = LanguageManager.GetLang("PatchMsgBoxTitle");
                    message = LanguageManager.GetLang("PatchMsgBoxContent");

                    Log.Error($"{title}: {message}");
                    break;
            }
        }
    }
}
