#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects.Skill;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Network.Handler.Agent.Action;

internal class ActionBuffAddResponse : IPacketHandler
{
    /// <summary>
    ///     Invokes the specified packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(Sessions.BotSession session, Packet packet)
    {
        var targetId = packet.ReadUInt();
        var skillId = packet.ReadUInt();
        var token = packet.ReadUInt();
        if (token == 0)
            return;

        var buff = new SkillInfo(skillId, token);
        if (targetId == session.Player.UniqueId)
        {
            var playerBuff = session.Player.Skills.GetSkillInfoById(buff.Id);
            if (playerBuff != null)
            {
                buff = playerBuff;
                playerBuff.Token = token;
            }

            session.Player.State.ActiveBuffs.Add(buff);

            EventManager.FireEvent("OnAddBuff", buff);

            Log.Notify($"Buff [{buff.Record.GetRealName()}] added.");

            return;
        }

        if (session.SpawnManager.TryGetEntity<SpawnedBionic>(targetId, out var entity))
            entity.State.ActiveBuffs.Add(buff);
    }

    #region Properites

    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB0BD;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    #endregion Properites
}
