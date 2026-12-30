#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Cryptography;
using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

internal class GlobalIdentificationRequest : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x2001;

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
        if (!session.Clientless)
            return;

        var serviceName = packet.ReadString();

        if (serviceName == "GatewayServer")
        {
            var response = new Packet(0x6100);
            response.WriteByte(session.ReferenceManager.DivisionInfo.Locale);
            response.WriteString("SR_Client");
            response.WriteUInt(session.ReferenceManager.VersionInfo.Version);

            session.Packets.SendPacket(response, PacketDestination.Server);
        }
        else if (serviceName == "AgentServer")
        {
            var selectedAccount = Accounts.SavedAccounts.Find(p =>
                p.Username == GlobalConfig.Profile.Bot.AutoLoginAccountUsername
            );
            if (selectedAccount == null)
            {
                Log.WarnLang("OasisReborn.Engine.Plugins.General", "AgentServerConnectingError");
                return;
            }

            Log.NotifyLang("OasisReborn.Engine.Plugins.General", "AuthAgentCertify");

            var opcode = (ushort)(session.ClientType == GameClientType.Rigid ? 0x6118 : 0x6103);
            var response = new Packet(opcode, true);
            response.WriteUInt(Kernel.Proxy.Token);

            if (session.ClientType == GameClientType.RuSro)
            {
                response.WriteString(GlobalConfig.Profile.RuSro.Login);
                response.WriteString(Sha256.ComputeHash(GlobalConfig.Profile.RuSro.Password));
            }
            else if (session.ClientType == GameClientType.Japanese)
            {
                response.WriteString(GlobalConfig.Profile.Jsro.Login);
                response.WriteString(Sha256.ComputeHash(GlobalConfig.Profile.Jsro.Token));
            }
            else
            {
                if (session.ClientType == GameClientType.Global && selectedAccount.Channel == 0x02)
                    response.WriteString(GlobalConfig.Profile.JcPlanet.Login);
                else
                    response.WriteString(selectedAccount.Username);

                if (
                    session.ClientType == GameClientType.Turkey
                    || session.ClientType == GameClientType.VTC_Game
                    || session.ClientType == GameClientType.Global
                    || session.ClientType == GameClientType.Korean
                    || session.ClientType == GameClientType.Taiwan
                )
                    response.WriteString(Sha256.ComputeHash(selectedAccount.Password));
                else
                    response.WriteString(selectedAccount.Password);
            }

            response.WriteByte(session.ReferenceManager.DivisionInfo.Locale);
            response.WriteBytes(session.MacAddress);
            session.Packets.SendPacket(response, PacketDestination.Server);
        }
    }
}
