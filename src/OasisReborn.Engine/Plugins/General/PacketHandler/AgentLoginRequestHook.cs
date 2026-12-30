#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Cryptography;
using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

internal class AgentLoginRequestHook : IPacketHook
{
    /// <summary>
    ///     Gets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x6103;

    /// <summary>
    ///     Gets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Server;

    /// <summary>
    ///     Replaces the packet and returns a new packet.
    /// </summary>
    /// <param name="packet"></param>
    /// <returns></returns>
    public Packet ReplacePacket(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (!GlobalConfig.Profile.Bot.EnableAutomatedLogin)
            return packet;

        var username = GlobalConfig.Profile.Bot.AutoLoginAccountUsername;

        var selectedAccount = Accounts.SavedAccounts.Find(p => p.Username == username);
        if (selectedAccount == null)
            return packet;

        if (session.Clientless)
            return packet;

        packet = new Packet(packet.Opcode, packet.Encrypted);
        packet.WriteUInt(Kernel.Proxy.Token);

        if (session.ClientType == GameClientType.RuSro)
        {
            packet.WriteString(GlobalConfig.Profile.RuSro.Login);
            packet.WriteString(Sha256.ComputeHash(GlobalConfig.Profile.RuSro.Password));
        }
        else if (session.ClientType == GameClientType.Japanese)
        {
            packet.WriteString(GlobalConfig.Profile.Jsro.Login);
            packet.WriteString(Sha256.ComputeHash(GlobalConfig.Profile.Jsro.Token));
        }
        else
        {
            if (session.ClientType == GameClientType.Global && selectedAccount.Channel == 0x02)
                packet.WriteString(GlobalConfig.Profile.JcPlanet.Login);
            else
                packet.WriteString(selectedAccount.Username);

            if (
                session.ClientType == GameClientType.Turkey
                || session.ClientType == GameClientType.VTC_Game
                || session.ClientType == GameClientType.Global
                || session.ClientType == GameClientType.Korean
                || session.ClientType == GameClientType.Taiwan
            )
                packet.WriteString(Sha256.ComputeHash(selectedAccount.Password));
            else
                packet.WriteString(selectedAccount.Password);
        }

        packet.WriteByte(session.ReferenceManager.DivisionInfo.Locale);
        packet.WriteBytes(session.MacAddress);
        packet.Lock();

        return packet;
    }
}
