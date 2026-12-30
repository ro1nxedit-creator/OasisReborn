#nullable disable
namespace OasisReborn.Core;

/// <summary>
///     TEMPORARY shim for the per-character config the ported objects read.
/// </summary>
public static class PlayerConfig
{
    public static PlayerConfigProfile Profile { get; } = new();

    public sealed class PlayerConfigProfile
    {
        public SkillSettings Skills { get; } = new();

        public ProtectionSettings Protection { get; } = new();
    }

    public sealed class SkillSettings
    {
        public bool UseSkillsInOrder { get; set; }
    }

    public sealed class ProtectionSettings
    {
        public bool CheckNoArrows { get; set; }
    }
}
