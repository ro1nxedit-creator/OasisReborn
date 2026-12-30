#nullable disable warnings
﻿using System.Collections.Generic;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Config.PlayerConfigProfile;

namespace OasisReborn.Engine.Training.Bundle.Resurrect;

internal class ResurrectBundle : IBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    /// <summary>
    ///     The Last resurrect party members
    /// </summary>
    public Dictionary<string, int> _lastResurrectedPlayers = new();

    public void Invoke()
    {
        if (Session.Party == null || Session.Party.Members == null || Session.Player.HasActiveVehicle)
            return;

        var skills = PlayerConfig.Profile.Skills;
        if (!skills.ResurrectPartyMembers)
            return;

        ushort resDelay = skills.ResDelaySeconds ?? SkillConfig.DefaultResDelaySeconds;
        ushort resRadius = skills.ResRadius ?? SkillConfig.DefaultResRadius;

        foreach (var member in Session.Party.Members)
        {
            if (
                _lastResurrectedPlayers.ContainsKey(member.Name)
                && Kernel.TickCount - _lastResurrectedPlayers[member.Name] < resDelay * 1000
            )
                continue;

            if (
                (
                    member.Player?.Movement.Source.DistanceTo(Session.Player.Movement.Source)
                    ?? member.Position.DistanceTo(Session.Player.Movement.Source)
                ) > resRadius
                || (
                    member.Player?.Movement.Source.HasCollisionBetween(Session.Player.Movement.Source)
                    ?? member.Position.HasCollisionBetween(Session.Player.Movement.Source)
                )
            )
                continue;

            if (member.Player?.State.LifeState != LifeState.Dead && (member.HealthMana & 0x0F) != 0)
                continue;

            if (!_lastResurrectedPlayers.ContainsKey(member.Name))
                _lastResurrectedPlayers.Add(member.Name, Kernel.TickCount);
            else
                _lastResurrectedPlayers[member.Name] = Kernel.TickCount;

            var moved = Session.Player.MoveTo(member.Player?.Movement.Source ?? member.Position, true);
            if (!moved)
                continue;

            Log.Status($"Resurrecting player {member.Name}");
            Session.SkillManager.ResurrectionSkill?.Cast(member.Player?.UniqueId ?? member.MemberId, true);
        }
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        //Nothing to do here
    }

    public void Stop()
    {
        //Nothing to do here
    }
}
