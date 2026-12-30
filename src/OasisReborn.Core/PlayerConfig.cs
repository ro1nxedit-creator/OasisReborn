#nullable disable
namespace OasisReborn.Core;

/// <summary>
///     TEMPORARY shim for the per-character config the ported objects read.
/// </summary>
public static class PlayerConfig
{
    public static PlayerConfigProfile Profile { get; } = new();

    /// <summary>
    ///     Loads the config of the given character. Not wired yet: the values stay at their defaults.
    /// </summary>
    public static void Load(string characterName) { }

    public sealed class PlayerConfigProfile
    {
        public SkillSettings Skills { get; } = new();

        public ProtectionSettings Protection { get; } = new();

        public TrainingSettings Training { get; } = new();

        public LureSettings Lure { get; } = new();

        public InventorySettings Inventory { get; } = new();

        public ShoppingSettings Shopping { get; } = new();
    }

    public sealed class SkillSettings
    {
        public bool UseSkillsInOrder { get; set; }
    }

    public sealed class ProtectionSettings
    {
        public bool CheckNoArrows { get; set; }
    }

    public sealed class TrainingSettings
    {
        public bool UseMount { get; set; } = true;

        public bool UseSpeedDrug { get; set; }
    }

    public sealed class LureSettings
    {
        public string SelectedScriptPath { get; set; } = string.Empty;
    }

    public sealed class InventorySettings
    {
        public bool AutoSort { get; set; } = true;
    }

    public sealed class ShoppingSettings
    {
        public List<string> SellList { get; set; } = new();

        public List<string> StoreList { get; set; } = new();
    }
}
