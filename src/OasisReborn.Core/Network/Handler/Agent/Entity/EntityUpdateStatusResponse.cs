#nullable disable warnings
﻿using System;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Entity;

internal class EntityUpdateStatusResponse : IPacketHandler
{

    private Sessions.BotSession _session;
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x3057;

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
        _session = session;
        var uniqueId = packet.ReadUInt();
        var updateSource = packet.ReadUShort(); //UpdateSource
        var updateFlag = (EntityUpdateStatusFlag)packet.ReadByte();

        if (uniqueId == _session.Player.UniqueId)
            UpdatePlayerStatus(packet, updateFlag);
        else if (_session.Player.Growth?.UniqueId == uniqueId)
            UpdateGrowthStatus(packet, updateFlag);
        else if (_session.Player.Fellow?.UniqueId == uniqueId)
            UpdateFellowStatus(packet, updateFlag);
        else if (_session.Player.Transport?.UniqueId == uniqueId)
            UpdateTransportStatus(packet, updateFlag);
        else if (_session.Player.JobTransport?.UniqueId == uniqueId)
            UpdateJobTransportStatus(packet, updateFlag);
        else if (_session.SpawnManager.TryGetEntity<SpawnedBionic>(uniqueId, out var entity))
            UpdateEntityStatus(packet, updateFlag, entity);
    }

    private void UpdatePlayerStatus(Packet packet, EntityUpdateStatusFlag updateFlag)
    {
        if ((updateFlag & EntityUpdateStatusFlag.HP) == EntityUpdateStatusFlag.HP)
        {
            _session.Player.Health = packet.ReadInt();
            EventManager.FireEvent("OnUpdateHP");
        }

        if ((updateFlag & EntityUpdateStatusFlag.MP) == EntityUpdateStatusFlag.MP)
        {
            _session.Player.Mana = packet.ReadInt();
            EventManager.FireEvent("OnUpdateMP");
        }

        if ((updateFlag & EntityUpdateStatusFlag.HPMP) != EntityUpdateStatusFlag.HPMP)
            EventManager.FireEvent("OnUpdateHPMP");

        if ((updateFlag & EntityUpdateStatusFlag.BadEffect) == EntityUpdateStatusFlag.BadEffect)
        {
            var effectPrevious = _session.Player.BadEffect;
            var effectCurrent = (BadEffect)packet.ReadUInt();
            var effectStarted = ~effectPrevious & effectCurrent;
            var effectEnded = effectPrevious & ~effectCurrent;

            foreach (BadEffect effectValue in Enum.GetValues(typeof(BadEffect)))
            {
                if (effectValue == BadEffect.None)
                    continue;

                byte effectLevel;

                if ((effectCurrent & effectValue) > BadEffect.Zombie)
                    effectLevel = packet.ReadByte(); //EffectLevel

                if ((effectStarted & effectValue) == effectValue)
                    Log.Warn($"You are under {effectValue} status.");

                if ((effectEnded & effectValue) == effectValue)
                    Log.Warn($"{effectValue} status has ended.");
            }

            _session.Player.BadEffect = effectCurrent;

            if (effectStarted != BadEffect.None)
                EventManager.FireEvent("OnPlayerBadEffect");

            if (effectEnded != BadEffect.None)
                EventManager.FireEvent("OnPlayerBadEffectEnd");
        }
    }

    private void UpdateGrowthStatus(Packet packet, EntityUpdateStatusFlag updateFlag)
    {
        if ((updateFlag & EntityUpdateStatusFlag.HP) == EntityUpdateStatusFlag.HP)
            _session.Player.Growth.Health = packet.ReadInt();

        if ((updateFlag & EntityUpdateStatusFlag.MP) == EntityUpdateStatusFlag.MP)
            packet.ReadUInt();

        if ((updateFlag & EntityUpdateStatusFlag.HPMP) != EntityUpdateStatusFlag.HPMP)
            EventManager.FireEvent("OnGrowthHealthUpdate");

        if ((updateFlag & EntityUpdateStatusFlag.BadEffect) == EntityUpdateStatusFlag.BadEffect)
        {
            var effectPrevious = _session.Player.Growth.BadEffect;
            var effectCurrent = (BadEffect)packet.ReadUInt();
            var effectStarted = ~effectPrevious & effectCurrent;
            var effectEnded = effectPrevious & ~effectCurrent;

            foreach (BadEffect effectValue in Enum.GetValues(typeof(BadEffect)))
            {
                if (effectValue == BadEffect.None)
                    continue;

                byte effectLevel;

                if ((effectCurrent & effectValue) > BadEffect.Zombie)
                    effectLevel = packet.ReadByte(); //EffectLevel

                if ((effectStarted & effectValue) == effectValue)
                    Log.Warn($"Your pet are under {effectValue} status.");

                if ((effectEnded & effectValue) == effectValue)
                    Log.Warn($"Your pet's bad status {effectValue} has ended.");
            }

            _session.Player.Growth.BadEffect = effectCurrent;

            if (effectStarted != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffect", _session.Player.Growth);

            if (effectEnded != BadEffect.None)
                EventManager.FireEvent("OnCosGrowthEffectEnd", _session.Player.Growth);
        }
    }

    private void UpdateFellowStatus(Packet packet, EntityUpdateStatusFlag updateFlag)
    {
        if ((updateFlag & EntityUpdateStatusFlag.HP) == EntityUpdateStatusFlag.HP)
            _session.Player.Fellow.Health = packet.ReadInt();

        if ((updateFlag & EntityUpdateStatusFlag.MP) == EntityUpdateStatusFlag.MP)
            packet.ReadUInt();

        if ((updateFlag & EntityUpdateStatusFlag.HPMP) != EntityUpdateStatusFlag.HPMP)
            EventManager.FireEvent("OnFellowHealthUpdate");

        if (updateFlag == EntityUpdateStatusFlag.Fellow)
        {
            _session.Player.Fellow.Satiety = packet.ReadInt();
            EventManager.FireEvent("OnFellowSatietyUpdate");
            //packet.ReadInt(); // bad status??
        }

        if ((updateFlag & EntityUpdateStatusFlag.BadEffect) == EntityUpdateStatusFlag.BadEffect)
        {
            var effectPrevious = _session.Player.Fellow.BadEffect;
            var effectCurrent = (BadEffect)packet.ReadUInt();
            var effectStarted = ~effectPrevious & effectCurrent;
            var effectEnded = effectPrevious & ~effectCurrent;

            foreach (BadEffect effectValue in Enum.GetValues(typeof(BadEffect)))
            {
                if (effectValue == BadEffect.None)
                    continue;

                byte effectLevel;

                if ((effectCurrent & effectValue) > BadEffect.Zombie)
                    effectLevel = packet.ReadByte(); //EffectLevel

                if ((effectStarted & effectValue) == effectValue)
                    Log.Warn($"Your fellow pet are under {effectValue} status.");

                if ((effectEnded & effectValue) == effectValue)
                    Log.Warn($"Your fellow pet's bad status {effectValue} has ended.");
            }

            _session.Player.Fellow.BadEffect = effectCurrent;

            if (effectStarted != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffect", _session.Player.Fellow);

            if (effectEnded != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffectEnd", _session.Player.Fellow);
        }
    }

    private void UpdateTransportStatus(Packet packet, EntityUpdateStatusFlag updateFlag)
    {
        if ((updateFlag & EntityUpdateStatusFlag.HP) == EntityUpdateStatusFlag.HP)
            _session.Player.Transport.Health = packet.ReadInt();

        if ((updateFlag & EntityUpdateStatusFlag.MP) == EntityUpdateStatusFlag.MP)
            packet.ReadUInt();

        if ((updateFlag & EntityUpdateStatusFlag.HPMP) != EntityUpdateStatusFlag.HPMP)
            EventManager.FireEvent("OnUpdateTransportHealth");

        if ((updateFlag & EntityUpdateStatusFlag.BadEffect) == EntityUpdateStatusFlag.BadEffect)
        {
            var effectPrevious = _session.Player.Transport.BadEffect;
            var effectCurrent = (BadEffect)packet.ReadUInt();
            var effectStarted = ~effectPrevious & effectCurrent;
            var effectEnded = effectPrevious & ~effectCurrent;

            foreach (BadEffect effectValue in Enum.GetValues(typeof(BadEffect)))
            {
                if (effectValue == BadEffect.None)
                    continue;

                byte effectLevel;

                if ((effectCurrent & effectValue) > BadEffect.Zombie)
                    effectLevel = packet.ReadByte(); //EffectLevel

                if ((effectStarted & effectValue) == effectValue)
                    Log.Warn($"Your vehicle is under bad status {effectValue}.");

                if ((effectEnded & effectValue) == effectValue)
                    Log.Warn($"Your vehicle's bad status {effectValue} has ended.");
            }

            _session.Player.Transport.BadEffect = effectCurrent;

            if (effectStarted != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffect", _session.Player.Transport);

            if (effectEnded != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffectEnd", _session.Player.Transport);
        }
    }

    private void UpdateJobTransportStatus(Packet packet, EntityUpdateStatusFlag updateFlag)
    {
        if ((updateFlag & EntityUpdateStatusFlag.HP) == EntityUpdateStatusFlag.HP)
            _session.Player.JobTransport.Health = packet.ReadInt();

        if ((updateFlag & EntityUpdateStatusFlag.MP) == EntityUpdateStatusFlag.MP)
            packet.ReadUInt();

        if ((updateFlag & EntityUpdateStatusFlag.HPMP) != EntityUpdateStatusFlag.HPMP)
            EventManager.FireEvent("OnUpdateJobTransportHealth");

        if ((updateFlag & EntityUpdateStatusFlag.BadEffect) == EntityUpdateStatusFlag.BadEffect)
        {
            var effectPrevious = _session.Player.JobTransport.BadEffect;
            var effectCurrent = (BadEffect)packet.ReadUInt();
            var effectStarted = ~effectPrevious & effectCurrent;
            var effectEnded = effectPrevious & ~effectCurrent;

            foreach (BadEffect effectValue in Enum.GetValues(typeof(BadEffect)))
            {
                if (effectValue == BadEffect.None)
                    continue;

                byte effectLevel;

                if ((effectCurrent & effectValue) > BadEffect.Zombie)
                    effectLevel = packet.ReadByte(); //EffectLevel

                if ((effectStarted & effectValue) == effectValue)
                    Log.Warn($"Your job vehicle is under bad status {effectValue}.");

                if ((effectEnded & effectValue) == effectValue)
                    Log.Warn($"Your job vehicle's bad status {effectValue} has ended.");
            }

            _session.Player.JobTransport.BadEffect = effectCurrent;

            if (effectStarted != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffect", _session.Player.JobTransport);

            if (effectEnded != BadEffect.None)
                EventManager.FireEvent("OnCosBadEffectEnd", _session.Player.JobTransport);
        }
    }

    private void UpdateEntityStatus(Packet packet, EntityUpdateStatusFlag updateFlag, SpawnedBionic bionic)
    {
        if ((updateFlag & EntityUpdateStatusFlag.HP) == EntityUpdateStatusFlag.HP)
        {
            var health = packet.ReadInt();
            bionic.Health = health;

            if (health <= 0 && _session.SelectedEntity?.UniqueId == bionic.UniqueId)
                _session.SelectedEntity = null;

            EventManager.FireEvent("OnUpdateEntityHp", bionic);
        }

        if ((updateFlag & EntityUpdateStatusFlag.MP) == EntityUpdateStatusFlag.MP)
            packet.ReadUInt();

        if ((updateFlag & EntityUpdateStatusFlag.BadEffect) == EntityUpdateStatusFlag.BadEffect) { }
    }
}
