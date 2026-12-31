#nullable disable warnings
﻿using OasisReborn.Core.Client.ReferenceObjects;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Objects;

namespace OasisReborn.Core.Network.Handler.Agent.Alchemy;

internal static class GenericAlchemyAckResponse
{
    public static void Invoke(Sessions.BotSession session, Packet packet, AlchemyType type)
    {
        session.AlchemyManager.IsFusing = false;

        EventManager.FireEvent("OnAlchemy", type);

        var result = packet.ReadByte();

        //Error
        if (result == 2)
        {
            EventManager.FireEvent("OnAlchemyError", packet.ReadUShort(), type);
            session.AlchemyManager.ActiveAlchemyItems = null;

            return;
        }

        var action = (AlchemyAction)packet.ReadByte();
        if (action == AlchemyAction.Cancel)
        {
            EventManager.FireEvent("OnAlchemyCanceled", type);
            session.AlchemyManager.ActiveAlchemyItems = null;

            return;
        }

        var isSuccess = packet.ReadBool();

        if (session.ClientType >= GameClientType.Chinese)
            packet.ReadByte(); //???

        var slot = packet.ReadByte();

        var oldItem = session.Player.Inventory.GetItemAt(slot);

        if (!isSuccess)
        {
            var isDestroyed = packet.ReadBool();

            if (isDestroyed)
            {
                EventManager.FireEvent("OnAlchemyDestroyed", oldItem, type);
                session.Player.Inventory.RemoveAt(slot);
                session.AlchemyManager.ActiveAlchemyItems = null;

                return;
            }
        }

        var newItem = InventoryItem.FromPacket(packet, slot, session);

        session.Player.Inventory.RemoveAt(slot);
        session.Player.Inventory.Add(newItem);

        EventManager.FireEvent(isSuccess ? "OnAlchemySuccess" : "OnAlchemyFailed", oldItem, newItem, type);
        EventManager.FireEvent("OnInventoryUpdate");
        session.AlchemyManager.ActiveAlchemyItems = null;
    }
}
