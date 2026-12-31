#nullable disable warnings
﻿using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Plugins.Skills.Subscriber;

namespace OasisReborn.Engine.Plugins.Skills
{
    public class SkillsPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Skills";
        public static SkillsPlugin Instance { get; private set; }
        public SkillsManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new SkillsManager { Session = OasisReborn.Core.Sessions.SessionManager.Current };
            Components.LearnMasteryHandler.Session = Manager.Session;
            LoadCharacterSubscriber.SubscribeEvents();
        }

        public void OnLoadCharacter() { }
    }
}
