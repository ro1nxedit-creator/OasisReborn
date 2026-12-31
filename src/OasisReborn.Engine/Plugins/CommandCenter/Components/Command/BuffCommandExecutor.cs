#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Components.Command;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class BuffCommandExecutor : ICommandExecutor
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public string CommandName => "buff";

    public string CommandDescription => "Cast all buffs";

    public bool Execute(bool silent)
    {
        if (!silent)
            Session.ShowNotification("[RSBot] Casting all buffs");

        var buffs = Session.SkillManager.Buffs.FindAll(p => !Session.Player.State.HasActiveBuff(p, out _) && p.CanBeCasted);
        if (buffs.Count == 0)
            return true;

        Log.Status("Buffing");

        foreach (var buff in buffs)
        {
            if (
                Session.Player.State.LifeState != LifeState.Alive
                || Session.Player.HasActiveVehicle
                || Session.Player.Untouchable
            )
                break;

            Log.Debug($"[ActionMapper] Casting buff {buff} ({buff.Record.Basic_Code})");

            buff.Cast(buff: true);
        }

        return true;
    }
}
