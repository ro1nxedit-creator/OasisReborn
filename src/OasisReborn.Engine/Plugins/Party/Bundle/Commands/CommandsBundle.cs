#nullable disable warnings
﻿using System;
using OasisReborn.Core;
using OasisReborn.Core.Network;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Engine.Plugins.Party.Bundle.Commands;

internal class CommandsBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    /// <summary>
    ///     Gets or sets the configuration.
    /// </summary>
    /// <value>
    ///     The configuration.
    /// </value>
    public CommandsConfig Config { get; set; }

    /// <summary>
    ///     Handle the bundle
    /// </summary>
    public void Handle(SpawnedPlayer player, string message)
    {
        if (StringComparer.InvariantCultureIgnoreCase.Equals(message, "traceme"))
        {
            if (Config.ListenFromList && Config.PlayerList.Contains(player.Name))
                SendTraceRequest(player.UniqueId);

            if (Config.ListenOnlyMaster && Session.Party.IsInParty)
                SendTraceRequest(player.UniqueId);
        }

        if (StringComparer.InvariantCultureIgnoreCase.Equals(message, "sitdown"))
        {
            if (Config.ListenFromList && Config.PlayerList.Contains(player.Name))
                SendSitdownRequest();

            if (Config.ListenOnlyMaster && Session.Party.IsInParty)
                SendSitdownRequest();
        }
    }

    /// <summary>
    ///     Send trace request by speficied uniqueId
    /// </summary>
    /// <param name="uniqueId">The unique id</param>
    private void SendTraceRequest(uint uniqueId)
    {
        var packet = new Packet(0x7074);
        packet.WriteByte(1);
        packet.WriteByte(3);
        packet.WriteByte(1);
        packet.WriteUInt(uniqueId);

        Session.Packets.SendPacket(packet, PacketDestination.Server);
    }

    /// <summary>
    ///     Send trace request by speficied uniqueId
    /// </summary>
    private void SendSitdownRequest()
    {
        var packet = new Packet(0x704F);
        packet.WriteByte(4);
        //packet.WriteUInt();

        Session.Packets.SendPacket(packet, PacketDestination.Server);
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        Config = new CommandsConfig
        {
            PlayerList = PlayerConfig.Profile.Party.CommandAllowedPlayers,
            ListenFromList = PlayerConfig.Profile.Party.ListenCommandsOnlyFromList,
            ListenOnlyMaster = PlayerConfig.Profile.Party.ListenCommandsFromMaster,
        };
    }
}
