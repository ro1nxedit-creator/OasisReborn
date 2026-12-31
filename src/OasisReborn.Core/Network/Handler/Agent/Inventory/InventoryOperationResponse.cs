#nullable disable warnings
﻿using System.Collections.Generic;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Cos;
using OasisReborn.Core.Objects.Inventory;
using OasisReborn.Core.Objects.Item;

namespace OasisReborn.Core.Network.Handler.Agent.Inventory;

internal class InventoryOperationResponse : IPacketHandler
{

    private Sessions.BotSession _session;
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xB034;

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
        var result = packet.ReadByte();
        if (result != 0x01)
        {
            var code = packet.ReadByte();

            Log.Debug($"ItemOperation error received:  [{result:X}] ({code:X})");
            return;
        }

        var type = (InventoryOperation)packet.ReadByte();
        switch (type)
        {
            case InventoryOperation.SP_UPDATE_SLOTS_INV:

                _session.Player.Inventory.Move(packet);

                //e.g when equipping a Bow (see ammo)
                if (packet.ReadBool())
                    if (packet.ReadByte() == 0x00)
                        _session.Player.Inventory.Move(packet);

                break;

            case InventoryOperation.SP_UPDATE_SLOTS_CHEST:
                _session.Player.Storage.Move(packet);
                break;

            case InventoryOperation.SP_DEPOSIT_ITEM:
                _session.Player.Inventory.MoveTo(_session.Player.Storage, packet);
                break;

            case InventoryOperation.SP_WITHDRAW_ITEM:
                _session.Player.Storage.MoveTo(_session.Player.Inventory, packet);
                break;

            case InventoryOperation.SP_PICK_ITEM:
                ParseFloorToInventory(packet, _session.Player.Inventory);
                break;

            case InventoryOperation.SP_DROP_ITEM:
                ParseDeleteItemByServer(packet);
                break;

            case InventoryOperation.SP_BUY_ITEM:
                ParseNpcToInventory(packet, _session.Player.Inventory, _session.Player.UniqueId);
                break;

            case InventoryOperation.SP_SELL_ITEM:
                ParseInventoryToNpc(packet, _session.Player.Inventory);
                break;

            case InventoryOperation.SP_DROP_GOLD:
                ParseGoldToFloor(packet);
                break;

            case InventoryOperation.SP_DEPOSIT_GOLD:
                ParseGoldToStorage(packet, _session.Player.Storage);
                break;

            case InventoryOperation.SP_WITHDRAW_GOLD:
                ParseStorageToGold(packet, _session.Player.Storage);
                break;

            case InventoryOperation.SP_ADD_ITEM_BY_SERVER:
                ParseAddItemByServer(packet);
                break;

            case InventoryOperation.SP_DEL_ITEM_BY_SERVER:
                ParseDeleteItemByServer(packet);
                break;

            case InventoryOperation.SP_UPDATE_SLOTS_INV_COS:
                ParseCosInventoryMoving(packet);
                break;

            case InventoryOperation.SP_PICK_ITEM_COS:
                ParseFloorToCos(packet);
                break;

            case InventoryOperation.SP_DROP_ITEM_COS:
                ParseCosToFloor(packet);
                break;

            case InventoryOperation.SP_BUY_ITEM_COS:
                ParseNpcToCos(packet);
                break;

            case InventoryOperation.SP_SELL_ITEM_COS:
                ParseCosToNpc(packet);
                break;

            case InventoryOperation.SP_DEL_COSITEM_BY_SERVER:
                ParseDeleteCosItemByServer(packet);
                break;

            case InventoryOperation.SP_BUY_CASH_ITEM:
                ParseMallToPlayer(packet);
                break;

            case InventoryOperation.SP_MOVE_ITEM_PET_PC:
                ParseCosToInventory(packet);
                break;

            case InventoryOperation.SP_MOVE_ITEM_PC_PET:
                ParseInventoryToCos(packet);
                break;

            case InventoryOperation.SP_PICK_ITEM_BY_OTHER:
                ParseOtherToInventory(packet);
                break;

            case InventoryOperation.SP_GUILD_CHEST_UPDATE_SLOT:
                _session.Player.GuildStorage.Move(packet);
                break;

            case InventoryOperation.SP_GUILD_CHEST_DEPOSIT_ITEM:
                _session.Player.Inventory.MoveTo(_session.Player.GuildStorage, packet);
                break;

            case InventoryOperation.SP_GUILD_CHEST_WITHDRAW_ITEM:
                _session.Player.GuildStorage.MoveTo(_session.Player.Inventory, packet);
                break;

            case InventoryOperation.SP_GUILD_CHEST_DEPOSIT_GOLD:
                ParseGoldToStorage(packet, _session.Player.GuildStorage);
                break;

            case InventoryOperation.SP_GUILD_CHEST_WITHDRAW_GOLD:
                ParseStorageToGold(packet, _session.Player.GuildStorage);
                break;

            case InventoryOperation.SP_RESTORE_SOLDITEM_INSHOP:
                ParseBuybackToInventory(packet);
                break;

            case InventoryOperation.SP_MOVE_ITEM_AVATAR_PC:

                _session.Player.Avatars.MoveTo(_session.Player.Inventory, packet);
                packet.ReadUShort(); // amount

                if (packet.ReadBool())
                    if (packet.ReadByte() == 0x23)
                        _session.Player.Avatars.MoveTo(_session.Player.Inventory, packet);

                break;

            case InventoryOperation.SP_MOVE_ITEM_PC_AVATAR:

                _session.Player.Inventory.MoveTo(_session.Player.Avatars, packet);
                packet.ReadUShort(); // amount

                if (packet.ReadBool())
                    if (packet.ReadByte() == 0x00)
                        _session.Player.Inventory.MoveTo(_session.Player.Avatars, packet);

                break;

            case InventoryOperation.SP_MOVE_ITEM_PC_JOB:

                _session.Player.Inventory.MoveTo(_session.Player.Job2, packet);
                packet.ReadUShort(); // amount

                break;

            case InventoryOperation.SP_MOVE_ITEM_JOB_PC:

                _session.Player.Job2.MoveTo(_session.Player.Inventory, packet);
                packet.ReadUShort(); // amount

                break;

            case InventoryOperation.SP_BUY_ITEM_WITH_TOKEN:
                ParseTokenNpcToInventory(packet);
                break;

            case InventoryOperation.SP_PICK_SPECIAL_GOODS:
                ParseFloorToSpecialtyBag(packet);
                break;

            case InventoryOperation.SP_MOVE_ITEM_BAG_TO_JOBTRANSPORT:

                var cosUniqueId = packet.ReadUInt();
                Cos cos = _session.Player.JobTransport;
                if (cos == null || cosUniqueId != cos.UniqueId)
                    return;

                _session.Player.Job2SpecialtyBag.MoveTo(cos.Inventory, packet);

                break;

            case InventoryOperation.SP_DELETE_BAG_ITEM_BY_SERVER:

                var sourceSlot = packet.ReadByte();
                _session.Player.Job2SpecialtyBag.RemoveAt(sourceSlot);

                break;

            default:
                Log.Error(
                    $"If you see this message i, please open an issue by explaining your last inventory operation! InventoryOperationType: {type}"
                );
                break;
        }

        EventManager.FireEvent("OnInventoryUpdate");
    }

    /// <summary>
    ///     Parses the floor to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseFloorToSpecialtyBag(Packet packet)
    {
        var unknown1 = packet.ReadUInt();

        ParseFloorToInventory(packet, _session.Player.Job2SpecialtyBag);
    }

    /// <summary>
    ///     Parses the floor to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseFloorToInventory(Packet packet, InventoryItemCollection inventory)
    {
        var destinationSlot = packet.ReadByte();

        if (destinationSlot == 0xFE) //gold
        {
            var goldAmount = packet.ReadUInt();
            _session.Player.Gold += goldAmount;

            EventManager.FireEvent("OnPickupGold", goldAmount);

            Log.Notify($"Picked up [{goldAmount}] gold");
            return;
        }

        var item = InventoryItem.FromPacket(packet, destinationSlot, _session);
        var itemAtSlot = inventory.GetItemAt(item.Slot);

        if (itemAtSlot != null)
        {
            itemAtSlot.Amount = item.Amount;

            EventManager.FireEvent("OnUpdateInventoryItem", itemAtSlot.Slot);
            Log.Debug(
                $"[Floor->Inventory] Merge item {itemAtSlot.Record.GetRealName()} (slot={destinationSlot}, amount={item.Amount})"
            );
        }
        else
        {
            inventory.Add(item);

            Log.Debug(
                $"[Floor->Inventory] Add item {item.Record.GetRealName()} (slot={destinationSlot}, amount={item.Amount}"
            );
        }

        Log.Notify($"Picked up item [{item.Record.GetRealName(true)}]");

        EventManager.FireEvent("OnPickupItem", item);
    }

    /// <summary>
    ///     Parses the NPC to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseNpcToInventory(Packet packet, InventoryItemCollection inventory, uint entityUniqueId)
    {
        byte[] destinationSlots = null;
        ushort amount = 0;
        byte itemAmount = 0;

        var tabIndex = packet.ReadByte();
        var tabSlot = packet.ReadByte();

        if (_session.ClientType >= GameClientType.Chinese && _session.ClientType != GameClientType.Rigid)
        {
            amount = packet.ReadUShort();
            itemAmount = packet.ReadByte();
            destinationSlots = packet.ReadBytes(itemAmount);
        }
        else
        {
            itemAmount = packet.ReadByte();
            destinationSlots = packet.ReadBytes(itemAmount);
            amount = packet.ReadUShort();
        }

        var npc = _session.SelectedEntity;
        if (npc == null)
        {
            Log.Debug("Could not determine which item was bought, since currently no entity is selected.");
            return;
        }

        var refShopGoodObj = _session.ReferenceManager.GetRefPackageItem(npc.Record.CodeName, tabIndex, tabSlot);
        var item = _session.ReferenceManager.GetRefItem(refShopGoodObj.RefItemCodeName);

        if (item.IsStackable && refShopGoodObj.Data > 0)
            amount = (ushort)refShopGoodObj.Data;

        Log.Notify($"Bought [{item.GetRealName(true)}] x {amount} from [{npc.Record.GetRealName()}]");

        //_ETC_
        if (itemAmount != destinationSlots.Length)
        {
            inventory.Add(
                new InventoryItem
                {
                    Session = _session,
                    Slot = destinationSlots[0],
                    Amount = amount,
                    ItemId = item.ID,
                    Durability = (uint)refShopGoodObj.Data,
                    Attributes = new ItemAttributesInfo((ulong)refShopGoodObj.Variance),
                    OptLevel = refShopGoodObj.OptLevel,
                }
            );

            EventManager.FireEvent("OnBuyItem", destinationSlots[0], entityUniqueId);
        }
        else
        {
            foreach (var slot in destinationSlots)
            {
                inventory.Add(
                    new InventoryItem
                    {
                        Session = _session,
                        Slot = slot,
                        Amount = amount,
                        ItemId = item.ID,
                        Durability = (uint)refShopGoodObj.Data,
                        Attributes = new ItemAttributesInfo((ulong)refShopGoodObj.Variance),
                        OptLevel = refShopGoodObj.OptLevel,
                    }
                );

                EventManager.FireEvent("OnBuyItem", slot, entityUniqueId);
            }
        }
    }

    /// <summary>
    ///     Parses the NPC to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseTokenNpcToInventory(Packet packet)
    {
        var inventory = _session.Player.Inventory;
        ParseNpcToInventory(packet, inventory, _session.Player.UniqueId);

        var unknown1 = packet.ReadByte();
        var tokenSlot = packet.ReadByte();
        var updatedTokenCount = packet.ReadUShort();
        var unknown2 = packet.ReadInt();

        inventory.UpdateItemAmount(tokenSlot, updatedTokenCount);
    }

    /// <summary>
    ///     Parses the inventory to NPC.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseInventoryToNpc(Packet packet, InventoryItemCollection inventory)
    {
        var sourceSlot = packet.ReadByte();
        var amount = packet.ReadUShort();
        var uniqueId = packet.ReadUInt();
        var buybackSlot = packet.ReadByte();

        var itemAtSlot = inventory.GetItemAt(sourceSlot);
        if (itemAtSlot == null)
            return;

        if (buybackSlot != byte.MaxValue)
        {
            buybackSlot -= 1;

            if (_session.ShoppingManager.BuybackList.ContainsKey(buybackSlot))
                _session.ShoppingManager.BuybackList[buybackSlot] = itemAtSlot;
            else
                _session.ShoppingManager.BuybackList.Add(buybackSlot, itemAtSlot);
        }

        if (amount == itemAtSlot.Amount)
        {
            inventory.RemoveAt(sourceSlot);

            Log.Debug(
                $"[Inventory->NPC] Remove item {itemAtSlot.Record.GetRealName()} (slot={sourceSlot}, amount={amount})"
            );
        }
        else
        {
            inventory.UpdateItemAmount(sourceSlot, (ushort)(itemAtSlot.Amount - amount));

            Log.Debug(
                $"[Inventory->NPC] Update item {itemAtSlot.Record.GetRealName()} (slot={sourceSlot}, amount={amount})"
            );
        }

        Log.Notify($"Sold item [{itemAtSlot.Record.GetRealName()}] x {amount}");
    }

    /// <summary>
    ///     Parses the gold to floor.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseGoldToFloor(Packet packet)
    {
        _session.Player.Gold -= packet.ReadULong();
    }

    /// <summary>
    ///     Parses the gold to storage.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseGoldToStorage(Packet packet, Storage storage)
    {
        var gold = packet.ReadULong();
        var userGold = _session.Player.Gold - gold;
        _session.Player.Gold = userGold;

        storage.Gold += userGold;

        EventManager.FireEvent("OnStorageGoldUpdated");
    }

    /// <summary>
    ///     Parses the storage to gold.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseStorageToGold(Packet packet, Storage storage)
    {
        var gold = packet.ReadULong();
        var userGold = _session.Player.Gold + gold;

        _session.Player.Gold = userGold;
        storage.Gold -= gold;

        EventManager.FireEvent("OnStorageGoldUpdated");
    }

    /// <summary>
    ///     Parses the add item by server.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseAddItemByServer(Packet packet)
    {
        var destinationSlot = packet.ReadByte();
        packet.ReadByte(); //Reason?

        _session.Player.Inventory.Add(InventoryItem.FromPacket(packet, destinationSlot, _session));
    }

    /// <summary>
    ///     Parses the delete item by server.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseDeleteItemByServer(Packet packet)
    {
        var sourceSlot = packet.ReadByte();
        _session.Player.Inventory.RemoveAt(sourceSlot);

        Log.Debug($"[Inventory->Delete] Remove item (slot={sourceSlot})");
    }

    /// <summary>
    ///     Parses the delete item by server.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseDeleteCosItemByServer(Packet packet)
    {
        var uniqueId = packet.ReadUInt();

        Cos cos = null;

        if (uniqueId == _session.Player.AbilityPet?.UniqueId)
            cos = _session.Player.AbilityPet;
        else if (uniqueId == _session.Player.JobTransport?.UniqueId)
            cos = _session.Player.JobTransport;

        if (cos == null)
            return;

        var sourceSlot = packet.ReadByte();
        var reason = packet.ReadByte();

        cos.Inventory.RemoveAt(sourceSlot);

        Log.Debug($"[Inventory->Delete] Remove cos item (slot={sourceSlot})");
    }

    /// <summary>
    ///     Parses the pet to pet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseCosInventoryMoving(Packet packet)
    {
        var uniqueId = packet.ReadUInt();

        Cos cos = null;

        if (uniqueId == _session.Player.AbilityPet?.UniqueId)
            cos = _session.Player.AbilityPet;
        else if (uniqueId == _session.Player.JobTransport?.UniqueId)
            cos = _session.Player.JobTransport;

        if (cos == null)
            return;

        cos.Inventory.Move(packet);
    }

    /// <summary>
    ///     Parses the floor to pet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseFloorToCos(Packet packet)
    {
        var uniqueId = packet.ReadUInt();

        Cos cos = null;

        if (uniqueId == _session.Player.AbilityPet?.UniqueId)
            cos = _session.Player.AbilityPet;
        else if (uniqueId == _session.Player.JobTransport?.UniqueId)
            cos = _session.Player.JobTransport;

        if (cos == null)
            return;

        ParseFloorToInventory(packet, cos.Inventory);
    }

    /// <summary>
    ///     Parses the pet to floor.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseCosToFloor(Packet packet)
    {
        var uniqueId = packet.ReadUInt();
        var sourceSlot = packet.ReadByte();

        Cos cos = null;

        if (uniqueId == _session.Player.AbilityPet?.UniqueId)
            cos = _session.Player.AbilityPet;
        else if (uniqueId == _session.Player.JobTransport?.UniqueId)
            cos = _session.Player.JobTransport;

        if (cos == null)
            return;

        cos.Inventory.RemoveAt(sourceSlot);
        Log.Debug($"[Pet->Floor] Remove item (slot={sourceSlot})");
    }

    /// <summary>
    ///     Parses the NPC to pet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseNpcToCos(Packet packet)
    {
        var uniqueId = packet.ReadUInt();

        Cos cos = null;

        if (uniqueId == _session.Player.AbilityPet?.UniqueId)
            cos = _session.Player.AbilityPet;
        else if (uniqueId == _session.Player.JobTransport?.UniqueId)
            cos = _session.Player.JobTransport;

        if (cos == null)
            return;

        ParseNpcToInventory(packet, cos.Inventory, cos.UniqueId);
    }

    /// <summary>
    ///     Parses the pet to NPC.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseCosToNpc(Packet packet)
    {
        var uniqueId = packet.ReadUInt();

        Cos cos = null;

        if (uniqueId == _session.Player.AbilityPet?.UniqueId)
            cos = _session.Player.AbilityPet;
        else if (uniqueId == _session.Player.JobTransport?.UniqueId)
            cos = _session.Player.JobTransport;

        if (cos == null)
            return;

        ParseInventoryToNpc(packet, cos.Inventory);
    }

    /// <summary>
    ///     Parses the mall to player.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseMallToPlayer(Packet packet)
    {
        var refShopGroupId = packet.ReadUShort();
        var groupIndex = packet.ReadByte();
        var tabIndex = packet.ReadByte();
        var slotIndex = packet.ReadByte();
        var itemCount = packet.ReadByte();

        var refShopGoodObj = _session.ReferenceManager.GetRefPackageItemById(
            refShopGroupId,
            groupIndex,
            tabIndex,
            slotIndex
        );
        var itemInfo = _session.ReferenceManager.GetRefItem(refShopGoodObj.RefItemCodeName);

        if (refShopGoodObj != null && itemInfo != null)
        {
            var itemSlots = packet.ReadBytes(itemCount);
            var quantity = packet.ReadUShort();

            var amount = refShopGoodObj.Data;

            if (itemCount != quantity)
                amount = quantity;

            if (amount == 0)
                amount = 1;

            foreach (var slot in itemSlots)
            {
                var item = new InventoryItem
                {
                    Session = _session,
                    Slot = slot,
                    Amount = (ushort)amount,
                    ItemId = itemInfo.ID,
                    Durability = (uint)refShopGoodObj.Data,
                    Attributes = new ItemAttributesInfo((ulong)refShopGoodObj.Variance),
                    OptLevel = refShopGoodObj.OptLevel,
                };

                if (_session.ClientType > GameClientType.Thailand)
                    item.Rental = RentInfo.FromPacket(packet);

                _session.Player.Inventory.Add(item);
            }
        }
    }

    /// <summary>
    ///     Parses the pet to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseCosToInventory(Packet packet)
    {
        var petUniqueId = packet.ReadUInt();

        var cos = _session.Player.AbilityPet;

        if (!_session.Player.HasActiveAbilityPet || cos.UniqueId != petUniqueId)
            return;

        cos.Inventory.MoveTo(_session.Player.Inventory, packet);
    }

    /// <summary>
    ///     Parses the inventory to pet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseInventoryToCos(Packet packet)
    {
        var petUniqueId = packet.ReadUInt();
        var cos = _session.Player.AbilityPet;

        if (!_session.Player.HasActiveAbilityPet || cos.UniqueId != petUniqueId)
            return;

        _session.Player.Inventory.MoveTo(cos.Inventory, packet);
    }

    /// <summary>
    ///     Parses the other to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseOtherToInventory(Packet packet)
    {
        var uniqueId = packet.ReadUInt(); // picker uniqueId

        var destinationSlot = packet.ReadByte();
        if (destinationSlot == 0xFE)
        {
            _session.Player.Gold += packet.ReadUInt();
        }
        else
        {
            var item = InventoryItem.FromPacket(packet, destinationSlot, _session);
            var itemAtSlot = _session.Player.Inventory.GetItemAt(destinationSlot);

            if (itemAtSlot == null)
                _session.Player.Inventory.Add(item);
            else
                itemAtSlot.Amount = item.Amount;

            EventManager.FireEvent("OnPartyPickItem", item);
        }
    }

    /// <summary>
    ///     Parses the buyback to inventory.
    /// </summary>
    /// <param name="packet">The packet.</param>
    private void ParseBuybackToInventory(Packet packet)
    {
        var destinationSlot = packet.ReadByte();
        var sourceSlot = packet.ReadByte();
        var amount = packet.ReadUShort();

        var itemAtSource = _session.ShoppingManager.BuybackList[sourceSlot];
        itemAtSource.Slot = destinationSlot;
        itemAtSource.Amount = amount;

        _session.Player.Inventory.Add(itemAtSource);

        Log.Debug("Buyback: " + itemAtSource.Record.GetRealName());
        var newBuybackList = new Dictionary<byte, InventoryItem>();

        foreach (var item in _session.ShoppingManager.BuybackList)
        {
            if (item.Key == sourceSlot)
                continue;

            newBuybackList.Add(item.Key > sourceSlot ? (byte)(item.Key - 1) : item.Key, item.Value);
        }

        _session.ShoppingManager.BuybackList = newBuybackList;
    }
}
