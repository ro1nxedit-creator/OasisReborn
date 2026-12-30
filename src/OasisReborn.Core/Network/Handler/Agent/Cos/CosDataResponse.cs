#nullable disable warnings
﻿using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Cos;

namespace OasisReborn.Core.Network.Handler.Agent;

internal class CosDataResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x30C8;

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
        var uniqueId = packet.ReadUInt();
        var objectId = packet.ReadUInt();

        var objChar = session.ReferenceManager.GetRefObjChar(objectId);
        if (objChar.TypeID2 == 2 && objChar.TypeID3 == 3)
        {
            var hp = packet.ReadInt();
            var maxHp = packet.ReadInt();
            maxHp = maxHp != 0 && maxHp != 200 ? maxHp : objChar.MaxHealth;

            switch (objChar.TypeID4)
            {
                case 1:

                    session.Player.Transport = new Transport
                    {
                        Id = objectId,
                        UniqueId = uniqueId,
                        Health = hp,
                        MaxHealth = maxHp,
                    };

                    session.Player.StopMoving();
                    session.Player.SetSpeed(objChar.Speed1, objChar.Speed2);

                    EventManager.FireEvent("OnSummonTransport");
                    EventManager.FireEvent("OnSummonCos", session.Player.Transport);

                    break;
                case 2:

                    session.Player.JobTransport = new JobTransport
                    {
                        Id = objectId,
                        UniqueId = uniqueId,
                        Health = hp,
                        MaxHealth = maxHp,
                        Inventory = new InventoryItemCollection(packet),
                        OwnerUniqueId = packet.ReadUInt(),
                    };

                    EventManager.FireEvent("OnSummonJobTransport");
                    EventManager.FireEvent("OnSummonCos", session.Player.JobTransport);

                    session.Player.StopMoving();
                    session.Player.SetSpeed(objChar.Speed1, objChar.Speed2);

                    break;
                case 3:

                    session.Player.Growth = new Growth
                    {
                        Id = objectId,
                        UniqueId = uniqueId,
                        Health = hp,
                        MaxHealth = maxHp,
                    };
                    session.Player.Growth.Deserialize(packet);

                    EventManager.FireEvent("OnSummonGrowth");
                    EventManager.FireEvent("OnSummonCos", session.Player.Growth);

                    break;
                case 4:

                    session.Player.AbilityPet = new Ability
                    {
                        Id = objectId,
                        UniqueId = uniqueId,
                        Health = hp,
                        MaxHealth = maxHp,
                    };

                    session.Player.AbilityPet.Deserialize(packet);
                    EventManager.FireEvent("OnSummonCos", session.Player.AbilityPet);
                    EventManager.FireEvent("OnSummonAbility");

                    break;
                case 9:

                    session.Player.Fellow = new Fellow
                    {
                        Id = objectId,
                        UniqueId = uniqueId,
                        Health = hp,
                        MaxHealth = maxHp,
                    };

                    session.Player.Fellow.Deserialize(packet);
                    EventManager.FireEvent("OnSummonCos", session.Player.Fellow);

                    break;
            }
        }
    }
}
