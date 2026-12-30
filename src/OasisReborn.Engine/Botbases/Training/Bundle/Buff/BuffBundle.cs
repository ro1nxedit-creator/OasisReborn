#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Training.Bundle.Buff;

internal class BuffBundle : IBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    private bool _invoked;
    private bool _buffBetweenAttacks { get; set; }

    /// <summary>
    ///     Invokes this instance.
    /// </summary>
    public void Invoke()
    {
        if (_invoked)
            return;

        if ((Session.Player.Untouchable || Session.Player.InAction) && !_buffBetweenAttacks)
            return;
        if ((Session.Player.Untouchable || Session.Player.Berzerking) && _buffBetweenAttacks)
            return;

        try
        {
            _invoked = true;

            /*
             * #377
             * I think the bug now fixed but As a precaution, I find it appropriate to keep this solution here.
             * If the last fix is working, I will remove this code block from here in v2.4
             * Temporary fixer:
             * Issue: Sometimes the buffs dont removing with token from the active buffs list
             *      Problems:
             *          ActionBuffRemoveResponse:0xb072 does not calling
             *          There have another opcode for remove buff with token
             */
            foreach (
                var buff in Session.SkillManager.Buffs.Union(new[] { Session.SkillManager.ImbueSkill, Session.SkillManager.ResurrectionSkill })
            )
            {
                if (buff == null)
                    continue;

                var isActive = Session.Player.State.HasActiveBuff(buff, out var info);
                if (isActive && buff.Isbugged && info.Isbugged)
                {
                    //#377 bug detected!
                    Log.Notify($"[#377] The buff [{buff.Token}-{buff.Record?.GetRealName()}] expired");

                    EventManager.FireEvent("OnRemoveBuff", info);

                    var playerSkill = Session.Player.Skills.GetSkillInfoById(info.Id);
                    playerSkill?.Reset();
                    Session.Player.State.TryRemoveActiveBuff(info.Token, out _);
                }
            }

            var buffs = Session.SkillManager.Buffs.FindAll(p => !Session.Player.State.HasActiveBuff(p, out _) && p.CanBeCasted);
            if (buffs == null || buffs.Count == 0)
                return;

            Log.Status("Buffing");

            foreach (var buff in buffs)
            {
                if (Session.Player.State.LifeState != LifeState.Alive || Session.Player.HasActiveVehicle)
                    break;

                if (Session.Player.State.HasActiveBuff(buff, out _) && !buff.HasCooldown)
                    break;

                Log.Debug($"Trying to cast buff: {buff} {buff.Record.Basic_Code}");

                buff.Cast(buff: true);
            }
        }
        finally
        {
            _invoked = false;
        }
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        _buffBetweenAttacks = PlayerConfig.Profile.Skills.CastBuffsBetweenAttacks;
        _invoked = false;
    }

    public void Stop()
    {
        _invoked = false;
    }
}
