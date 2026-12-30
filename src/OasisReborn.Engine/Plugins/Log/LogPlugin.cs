#nullable disable warnings
﻿using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.LogPanel
{
    public class LogPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.LogPanel";
        public static LogPlugin Instance { get; private set; }
        public LogManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new LogManager();
        }

        public void OnLoadCharacter() { }
    }
}
