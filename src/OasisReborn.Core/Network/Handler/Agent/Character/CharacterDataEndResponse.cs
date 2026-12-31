#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Quests;

namespace OasisReborn.Core.Network.Handler.Agent.Character;

internal class CharacterDataEndResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x34A6;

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
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        session.SpawnManager.Clear();

        packet = session.ChunkedPacket;
        packet.Lock();

        if (session.ClientType >= GameClientType.Thailand)
            packet.ReadUInt(); // serverTimestamp

        var modelId = packet.ReadUInt();

        var character = new Player(modelId);
        character.Session = session;
        character.Scale = packet.ReadByte();
        character.Level = packet.ReadByte();
        character.MaxLevel = packet.ReadByte();
        character.Experience = packet.ReadLong();
        character.SkillExperience = packet.ReadUInt();
        character.Gold = packet.ReadULong();
        character.SkillPoints = packet.ReadUInt();
        character.StatPoints = packet.ReadUShort();
        character.BerzerkPoints = packet.ReadByte();
        character.ExperienceChunk = packet.ReadUInt();
        character.Health = packet.ReadInt();
        character.Mana = packet.ReadInt();
        character.AutoInverstExperience = (AutoInverstType)packet.ReadByte();

        if (session.ClientType == GameClientType.Chinese_Old)
            character.DailyPK = (byte)packet.ReadUShort();
        else
            character.DailyPK = packet.ReadByte();

        character.TotalPK = packet.ReadUShort();
        character.PKPenaltyPoint = packet.ReadUInt();

        if (session.ClientType >= GameClientType.Thailand)
            character.BerzerkLevel = packet.ReadByte();

        if (session.ClientType > GameClientType.Thailand)
            /*character.PvpFlag = (PvpFlag)*/packet.ReadByte();

        if (session.ClientType >= GameClientType.Chinese)
        {
            if (session.ClientType != GameClientType.Chinese)
                packet.ReadByte();

            packet.ReadUInt(); //You can use VIP service until this time
            packet.ReadByte();

            if (
                session.ClientType == GameClientType.Turkey
                || session.ClientType == GameClientType.VTC_Game
                || session.ClientType == GameClientType.RuSro
                || session.ClientType == GameClientType.Taiwan
            )
                packet.ReadUInt();

            if (session.ClientType == GameClientType.Rigid)
                packet.ReadBytes(12);

            if (session.ClientType == GameClientType.VTC_Game)
                packet.ReadByte(); // ??

            if (session.ClientType == GameClientType.Taiwan)
                packet.ReadBytes(5);

            var serverCap = packet.ReadByte();
            Log.Notify($"The game server cap is {serverCap}!");

            if (
                session.ClientType != GameClientType.Korean
                && session.ClientType != GameClientType.Chinese
                && session.ClientType != GameClientType.Japanese
            )
                packet.ReadUShort();
        }

        character.Inventory = new CharacterInventory(packet) { Session = session };

        if (session.ClientType >= GameClientType.Thailand)
            character.Avatars = new InventoryItemCollection(packet);
        else
            character.Avatars = new InventoryItemCollection(5);

        // JOB2
        if (session.ClientType > GameClientType.Vietnam)
        {
            character.Job2SpecialtyBag = new InventoryItemCollection(packet);

            character.Job2 = new InventoryItemCollection(packet);
        }

        character.Skills = Skills.FromPacket(packet);
        character.QuestLog = QuestLog.FromPacket(packet);
        character.QuestLog.Session = session;

        packet.ReadByte(); // Unknown

        if (session.ClientType > GameClientType.Thailand)
        {
            var collectionBookStartedThemeCount = packet.ReadUInt();
            for (var i = 0; i < collectionBookStartedThemeCount; i++)
            {
                packet.ReadUInt(); //index
                packet.ReadUInt(); //Starttime
                packet.ReadUInt(); //pages
            }
        }

        character.ParseBionicDetails(packet);

        character.Name = packet.ReadString();
        character.JobInformation = JobInfo.FromPacket(packet);
        character.State.PvpState = (PvpState)packet.ReadByte();
        character.OnTransport = packet.ReadBool(); //On transport?
        character.InCombat = packet.ReadBool();

        if (session.ClientType >= GameClientType.Chinese)
            packet.ReadByte();

        if (character.OnTransport)
            character.TransportUniqueId = packet.ReadUInt();

        if (session.ClientType >= GameClientType.Chinese)
            packet.ReadUInt(); //unkUint2 i think it is using for balloon event or buff for events

        if (session.ClientType > GameClientType.Vietnam)
            packet.ReadByte();

        packet.ReadByte(); //PVP dress for the CTF event //0 = Red Side, 1 = Blue Side, 0xFF = None

        if (
            session.ClientType > GameClientType.Chinese
            && session.ClientType != GameClientType.Global
            && session.ClientType != GameClientType.Rigid
            && session.ClientType != GameClientType.RuSro
            && session.ClientType != GameClientType.Korean
            && session.ClientType != GameClientType.VTC_Game
            && session.ClientType != GameClientType.Japanese
        )
        {
            packet.ReadByte(); // 0xFF
            packet.ReadUShort(); // 0xFF
            packet.ReadUShort(); // 0xFF
        }

        //GuideFlag
        if (session.ClientType >= GameClientType.Thailand)
            packet.ReadULong();
        else
            packet.ReadUInt();

        if (
            session.ClientType == GameClientType.Chinese_Old
            || session.ClientType == GameClientType.Chinese
            || session.ClientType == GameClientType.Global
            || session.ClientType == GameClientType.RuSro
            || session.ClientType == GameClientType.Korean
            || session.ClientType == GameClientType.VTC_Game
            || session.ClientType == GameClientType.Japanese
        )
            packet.ReadByte();

        if (session.ClientType == GameClientType.Chinese)
            packet.ReadByte();

        character.JID = packet.ReadUInt();
        character.IsGameMaster = packet.ReadBool();

        // Load Notification sound settings

        //Set instance..
        session.Player = character;
        session.ChunkedPacket = null;

        EventManager.FireEvent("OnLoadCharacter");


        if (!session.Clientless)
            return;

        session.Packets.SendPacket(new Packet(0x3012), PacketDestination.Server);
        session.Ready = true;
    }
}
