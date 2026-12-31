#nullable disable warnings
﻿using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Plugins.Party.Subscribers;

namespace OasisReborn.Engine.Plugins.Party
{
    public class PartyPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Party";
        public static PartyPlugin Instance { get; private set; }
        public PartyManager Manager { get; private set; }

        public void Initialize()
        {
            PartySubscriber.SubscribeEvents();
            Instance = this;
            Manager = new PartyManager { Session = OasisReborn.Core.Sessions.SessionManager.Current };
            PartySubscriber.Session = Manager.Session;
            Bundle.Container.Attach(Manager.Session);
        }

        public void OnLoadCharacter() { }
    }
}
