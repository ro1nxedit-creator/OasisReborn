#nullable disable warnings
using System.Collections.Generic;

namespace OasisReborn.Core.Config.PlayerConfigProfile
{
    public class InventoryConfig
    {
        public bool AutoSort { get; set; } = true;
        public List<string> ItemsAtTrainplace { get; set; } = new();
        public List<string> AutoUseAccordingToPurpose { get; set; } = new();
    }
}
