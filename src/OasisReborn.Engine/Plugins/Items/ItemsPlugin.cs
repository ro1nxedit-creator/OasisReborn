#nullable disable warnings
﻿using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.Items
{
    public class ItemsPlugin : IPlugin
    {
        /// <inheritdoc />
        public string InternalName => "OasisReborn.Engine.Plugins.Items";
        public static ItemsPlugin Instance { get; private set; }
        public ItemsManager Manager { get; private set; }

        /// <inheritdoc />
        public void Initialize()
        {
            Instance = this;
            Manager = new ItemsManager();
        }

        /// <inheritdoc />
        public void OnLoadCharacter() { }
    }
}
