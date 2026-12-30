#nullable disable warnings
﻿using OasisReborn.Core.Event;

namespace OasisReborn.Core.Network.Handler.Agent;

internal class CosUpdateResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0x30C9;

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
        var type = packet.ReadByte();

        if (session.Player.Growth?.UniqueId == uniqueId)
        {
            switch (type)
            {
                case 1:
                    EventManager.FireEvent("OnTerminateCos", session.Player.Growth);
                    session.Player.Growth = null;
                    break;

                case 2: // update inventory

                    break;

                case 3:
                    var experience = packet.ReadLong();
                    var source = packet.ReadUInt();
                    if (source == session.Player.Growth.UniqueId)
                        return;

                    session.Player.Growth.Experience += experience;

                    var iLevel = session.Player.Growth.Level;
                    while (session.Player.Growth.Experience > session.ReferenceManager.GetRefLevel(iLevel).Exp_C)
                    {
                        session.Player.Growth.Experience -= session.ReferenceManager.GetRefLevel(iLevel).Exp_C;
                        iLevel++;
                    }

                    if (session.Player.Growth.Level < iLevel)
                    {
                        session.Player.Growth.Level = iLevel;
                        EventManager.FireEvent("OnGrowthLevelUp");
                        Log.Notify(
                            $"Congratulations, your pet [{session.Player.Growth.Name}] level has increased to [{session.Player.Growth.Level}]"
                        );
                    }

                    EventManager.FireEvent("OnGrowthExperienceUpdate");
                    break;

                case 4:
                    session.Player.Growth.CurrentHungerPoints = packet.ReadUShort();
                    EventManager.FireEvent("OnGrowthHungerUpdate");
                    break;

                case 5:
                    session.Player.Growth.Name = packet.ReadString();
                    EventManager.FireEvent("OnGrowthNameChange");
                    break;

                case 7:

                    session.Player.Growth.Id = packet.ReadUInt();
                    var record = session.Player.Growth.Record;
                    if (record != null)
                        session.Player.Growth.Health = session.Player.Growth.MaxHealth = record.MaxHealth;

                    break;

                default:

                    Log.Debug("Pet update: " + type.ToString("X"));
                    break;
            }
        }
        else if (session.Player.Fellow?.UniqueId == uniqueId)
        {
            switch (type)
            {
                case 1:
                    EventManager.FireEvent("OnTerminateCos", session.Player.Fellow);
                    session.Player.Fellow = null;
                    EventManager.FireEvent("OnTerminateFellow");
                    break;

                case 2: // update inventory

                    break;

                case 3:
                    var experience = packet.ReadLong();
                    var source = packet.ReadUInt();
                    if (source == session.Player.Fellow.UniqueId)
                        return;

                    session.Player.Fellow.Experience += experience;

                    var iLevel = session.Player.Fellow.Level;
                    while (session.Player.Fellow.Experience > session.ReferenceManager.GetRefLevel(iLevel).Exp_C_Pet2)
                    {
                        session.Player.Fellow.Experience -= session.ReferenceManager.GetRefLevel(iLevel).Exp_C_Pet2;
                        iLevel++;
                    }

                    if (session.Player.Fellow.Level < iLevel)
                    {
                        session.Player.Fellow.Level = iLevel;
                        session.Player.Fellow.MaxHealth = session.Player.Fellow.Health;
                        EventManager.FireEvent("OnFellowLevelUp");
                        Log.Notify(
                            $"Congratulations, your fellow pet [{session.Player.Fellow.Name}] level has increased to [{session.Player.Fellow.Level}]"
                        );
                    }

                    EventManager.FireEvent("OnFellowExperienceUpdate");
                    break;

                case 4:
                    session.Player.Fellow.Satiety = packet.ReadUShort();
                    EventManager.FireEvent("OnFellowSatietyUpdate");
                    break;

                case 5:
                    session.Player.Fellow.Name = packet.ReadString();
                    EventManager.FireEvent("OnFellowNameChange");
                    break;

                case 7:

                    session.Player.Fellow.Id = packet.ReadUInt();
                    var record = session.Player.Fellow.Record;
                    if (record != null)
                        session.Player.Fellow.Health = session.Player.Fellow.MaxHealth = record.MaxHealth;

                    break;

                case 8:
                    packet.ReadULong(); //gained pet exp
                    packet.ReadULong(); //gained skill exp
                    packet.ReadUInt(); //total stored SP
                    packet.ReadUInt(); //mob id
                    break;

                default:

                    Log.Debug("Pet update: " + type.ToString("X"));
                    break;
            }
        }
        else if (session.Player.AbilityPet?.UniqueId == uniqueId)
        {
            switch (type)
            {
                case 1:
                    EventManager.FireEvent("OnTerminateCos", session.Player.AbilityPet);
                    session.Player.AbilityPet = null;
                    EventManager.FireEvent("OnTerminateAbilityPet");
                    break;

                case 2:
                    session.Player.AbilityPet.Inventory.Deserialize(packet);

                    EventManager.FireEvent("OnUpdateAbilityPetInventorySize");
                    break;

                case 5:
                    session.Player.AbilityPet.Name = packet.ReadString();
                    EventManager.FireEvent("OnAbilityPetNameChange");
                    break;
            }
        }
        else if (session.Player.Transport?.UniqueId == uniqueId)
        {
            EventManager.FireEvent("OnTerminateCos", session.Player.Transport);
            session.Player.Transport = null;
            EventManager.FireEvent("OnTerminateVehicle");
        }
        else if (session.Player.JobTransport?.UniqueId == uniqueId)
        {
            switch (type)
            {
                case 1:
                    EventManager.FireEvent("OnTerminateCos", session.Player.JobTransport);
                    session.Player.JobTransport = null;
                    EventManager.FireEvent("OnTerminateJobTransport");
                    break;

                case 2:
                    session.Player.JobTransport.Inventory.Deserialize(packet);

                    EventManager.FireEvent("OnUpdateJobTransportInventory");
                    break;
            }
        }
    }
}
