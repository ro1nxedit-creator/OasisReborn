#nullable disable warnings
﻿using System.Collections.Generic;
using System.Linq;
using OasisReborn.Core;

namespace OasisReborn.Engine.Plugins.Inventory
{
    public class InventoryManager
    {
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

        /// <summary>
        /// Uses an item from a specific slot
        /// </summary>
        public void UseItemBySlot(byte slot)
        {
            var item = Session.Player.Inventory.GetItemAt(slot);
            item?.Use();
        }

        /// <summary>
        /// Drops an item from a specific slot
        /// </summary>
        public void DropItemBySlot(byte slot)
        {
            var item = Session.Player.Inventory.GetItemAt(slot);
            item?.Drop();
        }

        /// <summary>
        /// Toggeles the state of an item for the use at the Trainingplace
        /// </summary>
        public bool ToggleItemAtTrainplaceByCodeName(string codeName)
        {
            var items = PlayerConfig.Profile.Inventory.ItemsAtTrainplace;
            bool isEnabled;

            if (items.Contains(codeName))
            {
                items.Remove(codeName);
                isEnabled = false;
            }
            else
            {
                items.Add(codeName);
                isEnabled = true;
            }

            PlayerConfig.Profile.Inventory.ItemsAtTrainplace = items;
            PlayerConfig.Save();
            return isEnabled;
        }

        /// <summary>
        /// Toggeles the state of an item for the automatic use
        /// </summary>
        public bool ToggleAutoUseByCodeName(string codeName)
        {
            var items = PlayerConfig.Profile.Inventory.AutoUseAccordingToPurpose;
            bool isNowEnabled;

            if (items.Contains(codeName))
            {
                items.Remove(codeName);
                isNowEnabled = false;
            }
            else
            {
                items.Add(codeName);
                isNowEnabled = true;
            }

            PlayerConfig.Profile.Inventory.AutoUseAccordingToPurpose = items;
            PlayerConfig.Save();
            return isNowEnabled;
        }

        public List<string> GetItemsAtTrainplace() => PlayerConfig.Profile.Inventory.ItemsAtTrainplace;

        public List<string> GetItemsByPurpose() => PlayerConfig.Profile.Inventory.AutoUseAccordingToPurpose;
    }
}
