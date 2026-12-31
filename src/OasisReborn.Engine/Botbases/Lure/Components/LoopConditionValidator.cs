#nullable disable warnings
﻿using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Engine.Lure.Components;

internal class LoopConditionValidator
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public static string CheckLoopConditions()
    {
        if (Session.Player.State.LifeState == LifeState.Dead)
            return "[Lure] Pausing lure bot because the player is dead.";

        if (!CheckNumPartyMember())
            return $"[Lure] Pausing lure bot because there are less than {LureConfig.NumPartyMember} in the party.";

        if (!CheckNumPartyMemberDead())
            return $"[Lure] Pausing lure bot because there more than {LureConfig.NumPartyMemberDead} people in the party are dead.";

        if (!CheckNumPartyMembersOnSpot())
            return $"[Lure] Pausing lure bot because there are less than {LureConfig.NumPartyMembersOnSpot} party members on the spot.";

        if (!CheckNumMonsterType())
            return $"[Lure] Pausing lure bot because there are more monsters than {LureConfig.NumMonsterType} monsters around.";

        return null;
    }

    private static bool CheckNumPartyMember()
    {
        if (!LureConfig.StopIfNumPartyMember)
            return true;

        //Skip check if player is not in a pt.
        if (Session.Party == null || Session.Party.Members == null)
            return true;

        return Session.Party.Members.Count > LureConfig.NumPartyMember;
    }

    private static bool CheckNumPartyMemberDead()
    {
        if (!LureConfig.StopIfNumPartyMemberDead)
            return true;

        //Skip check if player is not in a pt.
        if (Session.Party == null || Session.Party.Members == null)
            return true;

        return Session.Party.Members.Count(p => p.Player != null && p.Player.State.LifeState == LifeState.Dead)
            < LureConfig.NumPartyMemberDead;
    }

    private static bool CheckNumPartyMembersOnSpot()
    {
        if (!LureConfig.StopIfNumPartyMembersOnSpot)
            return true;

        //Skip check if player is not in a pt.
        if (Session.Party == null || Session.Party.Members == null)
            return true;

        return Session.Party.Members.Count(p =>
                (
                    p.Player?.Movement.Source.DistanceTo(LureConfig.Area.Position)
                    ?? p.Position.DistanceTo(LureConfig.Area.Position)
                ) < 100
            ) > LureConfig.NumPartyMembersOnSpot;
    }

    private static bool CheckNumMonsterType()
    {
        if (!LureConfig.StopIfNumMonsterType)
            return true;

        if (
            !Session.SpawnManager.TryGetEntities<SpawnedMonster>(
                m =>
                    m.Rarity >= LureConfig.SelectedMonsterType && m.Position.DistanceTo(LureConfig.Area.Position) <= 15,
                out var mobs
            )
        )
            return true;

        return mobs.Count() < LureConfig.NumMonsterType;
    }
}
