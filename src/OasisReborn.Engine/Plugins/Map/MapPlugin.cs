#nullable disable warnings
﻿using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.Map
{
    public class MapPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Map";
        public static MapPlugin Instance { get; private set; }
        public MapManager Manager { get; private set; }

        public void Initialize()
        {
            Instance = this;
            Manager = new MapManager();
        }

        public void OnLoadCharacter() { }
    }
}
