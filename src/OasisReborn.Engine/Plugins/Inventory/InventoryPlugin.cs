#nullable disable warnings
﻿using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Plugins.Inventory.Subscriber;

namespace OasisReborn.Engine.Plugins.Inventory
{
    public class InventoryPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Inventory";
        public static InventoryPlugin Instance { get; private set; }
        public InventoryManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new InventoryManager { Session = OasisReborn.Core.Sessions.SessionManager.Current };
            BuyItemSubscriber.Session = OasisReborn.Core.Sessions.SessionManager.Current;
            UseItemAtTrainplaceSubscriber.Session = BuyItemSubscriber.Session;
            InventoryUpdateSubscriber.Session = BuyItemSubscriber.Session;
            BuyItemSubscriber.SubscribeEvents();
            InventoryUpdateSubscriber.SubscribeEvents();
            UseItemAtTrainplaceSubscriber.SubscribeEvents();
        }

        public void OnLoadCharacter() { }
    }
}
