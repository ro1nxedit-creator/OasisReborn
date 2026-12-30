#nullable disable warnings
﻿using OasisReborn.Core.Plugins;
using OasisReborn.Engine.Plugins.Statistics.Stats;

namespace OasisReborn.Engine.Plugins.Statistics
{
    public class StatisticsPlugin : IPlugin
    {
        public string InternalName => "OasisReborn.Engine.Plugins.Statistics";

        public void Initialize()
        {
            CalculatorRegistry.Initialize();
        }

        public void OnLoadCharacter() { }
    }
}
