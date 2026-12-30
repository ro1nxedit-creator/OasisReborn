#nullable disable warnings
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Skills.Subscriber;

internal static class LoadCharacterSubscriber
{
    public static void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnLoadCharacter", LoadSkillSettings);
    }

    private static void LoadSkillSettings()
    {
        SkillsPlugin.Instance.Manager.ApplyAttackSkills();
        SkillsPlugin.Instance.Manager.ApplyBuffSkills();
    }
}
