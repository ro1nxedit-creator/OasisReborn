#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Training.Bundle.Attack;

internal class AttackBundle : IBundle
{
    public OasisReborn.Core.Sessions.BotSession Session { get; internal set; }

    /// <summary>
    ///     The last tick count for checking func call
    /// </summary>
    private int _lastTick = Kernel.TickCount;

    /// <summary>
    ///     Invokes this instance.
    /// </summary>
    public void Invoke()
    {
        if (Session.SelectedEntity == null || !Session.Player.CanAttack)
            return;

        if (Session.SelectedEntity.IsBehindObstacle)
        {
            Log.Debug("Deselecting entity because it moved behind an obstacle!");

            if (Session.Player.InAction)
                Session.SkillManager.CancelAction();

            Session.SelectedEntity?.TryDeselect();
            Session.SelectedEntity = null;

            return;
        }

        bool dontFollowMobs = PlayerConfig.Profile.Training.DontFollowMobs;
        if (dontFollowMobs && !Container.Bot.Area.IsInSight(Session.SelectedEntity))
        {
            Log.Debug("Deselecting entity because it moved far away from training area!");

            if (Session.Player.InAction)
                Session.SkillManager.CancelAction();

            Session.SelectedEntity?.TryDeselect();
            Session.SelectedEntity = null;

            double distance = Session.Player.Position.DistanceTo(Container.Bot.Area.Position);
            bool hasCollision = Session.Player.Position.HasCollisionBetween(Container.Bot.Area.Position);

            if (distance > Container.Bot.Area.Radius && !hasCollision)
                Session.Player.MoveTo(Container.Bot.Area.Position, false);

            return;
        }

        if (
            Session.SkillManager.ImbueSkill != null
            && !Session.Player.State.HasActiveBuff(Session.SkillManager.ImbueSkill, out _)
            && Session.SkillManager.ImbueSkill.CanBeCasted
        )
            Session.SkillManager.ImbueSkill.Cast(buff: true);

        if (Kernel.TickCount - _lastTick < 500)
            return;

        _lastTick = Kernel.TickCount;

        //if (Session.Player.InAction && !Session.SkillManager.IsLastCastedBasic)
        //  return;

        var useTeleportSkill = PlayerConfig.Profile.Skills.UseTeleportSkill;
        if (useTeleportSkill && CastTeleportation())
            return;

        //var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var skill = Session.SkillManager.GetNextSkill();

        //Log.Debug($"Getnextskill: {stopwatch.ElapsedMilliseconds} Action:{Session.Player.InAction} Entity:{Session.SelectedEntity != null} LA:{Session.SkillManager.IsLastCastedBasic} Skill:{skill}");

        if (!Session.Player.InAction)
            Log.Status("Attacking");

        if (skill == null)
        {
            if (Session.Player.InAction)
                return;

            if (PlayerConfig.Profile.Skills.UseDefaultAttack)
                Session.SkillManager.CastAutoAttack();

            return;
        }

        if (Session.Player.InAction && Session.SkillManager.IsLastCastedBasic)
            Session.SkillManager.CancelAction();

        var uniqueId = Session.SelectedEntity?.UniqueId;
        if (uniqueId == null)
            return;

        skill?.Cast(uniqueId.Value);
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
        //Nothing to do
    }

    /// <summary>
    ///     Casts the teleportation skill if it's set up.
    /// </summary>
    /// <returns></returns>
    private bool CastTeleportation()
    {
        if (Session.SkillManager.TeleportSkill?.CanBeCasted != true || Session.SelectedEntity?.State.LifeState != LifeState.Alive)
            return false;

        var distanceToMonster = Session.SelectedEntity?.DistanceToPlayer;
        var availableDistance = Session.SkillManager.TeleportSkill.Record.Params[3] / 10;

        if (availableDistance <= 0)
        {
            Log.Warn("The selected teleportation skill does not have a distance. Is this really a teleport skill?");
        }
        else
        {
            var distanceAfterCasting = distanceToMonster - availableDistance;
            if (distanceAfterCasting < 0)
                distanceAfterCasting *= -1;

            if (distanceAfterCasting < distanceToMonster)
            {
                Session.SkillManager.TeleportSkill.CastAt(Session.SelectedEntity.Position);

                Log.Debug(
                    $"Used teleportation skill [{Session.SkillManager.TeleportSkill.Record.GetRealName()}] (before: {distanceToMonster}m, after: {distanceAfterCasting}m, traveled: {availableDistance}m)"
                );

                return true;
            }
        }

        return false;
    }
}
