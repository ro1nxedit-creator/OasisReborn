#nullable disable warnings
using OasisReborn.Core.Client;
﻿using OasisReborn.Core.Client.ReferenceObjects;
using OasisReborn.Core.Network;

namespace OasisReborn.Core.Objects.Spawn;

public class SpawnedSpellArea : SpawnedEntity
{
    /// <summary>
    ///     Gets or sets the skill identifier.
    /// </summary>
    public uint SkillId;

    /// <summary>
    ///     Gets or sets the record.
    /// </summary>
    /// <value>
    ///     The record.
    /// </value>
    public new RefSkill Record => ReferenceManager.Current.GetRefSkill(SkillId);

    /// <summary>
    ///     Froms the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    /// <returns></returns>
    internal static SpawnedSpellArea FromPacket(Packet packet)
    {
        //UNK0
        if (ClientVersion.ClientType >= GameClientType.Chinese)
            packet.ReadUInt();
        else
            packet.ReadUShort();

        var spellArea = new SpawnedSpellArea { SkillId = packet.ReadUInt(), UniqueId = packet.ReadUInt() };

        spellArea.Movement.Source = Position.FromPacket(packet);

        return spellArea;
    }
}
