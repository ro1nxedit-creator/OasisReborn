using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Objects.Skill;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Plugins.Skills;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One skill in the skills page: its name and level.
/// </summary>
public sealed class SkillRowViewModel
{
    public SkillRowViewModel(SkillInfo skill)
    {
        Skill = skill;
        Name = GetName(skill);
        Level = GetLevel(skill);
    }

    public SkillInfo Skill { get; }

    public string Name { get; }

    public string Level { get; }

    private static string GetName(SkillInfo skill)
    {
        try
        {
            return skill.Record?.GetRealName() ?? $"Skill {skill.Id}";
        }
        catch
        {
            return $"Skill {skill.Id}";
        }
    }

    private static string GetLevel(SkillInfo skill)
    {
        try
        {
            return $"Lv {skill.Record?.Basic_Level ?? 0}";
        }
        catch
        {
            return "—";
        }
    }
}

/// <summary>
///     The skills page: the learned skills, the chosen buffs, the attack skills per monster rarity,
///     and the two buttons that rebuild the attack and buff skill lists from the settings.
/// </summary>
public partial class SkillsPageViewModel : ObservableObject
{
    public ObservableCollection<SkillRowViewModel> KnownSkills { get; } = new();

    public ObservableCollection<SkillRowViewModel> Buffs { get; } = new();

    public ObservableCollection<string> AttackSkills { get; } = new();

    public string ImbueSkill => Describe(SessionManager.Current.SkillManager.ImbueSkill);

    public string ResurrectionSkill => Describe(SessionManager.Current.SkillManager.ResurrectionSkill);

    public string TeleportSkill => Describe(SessionManager.Current.SkillManager.TeleportSkill);

    /// <summary>
    ///     Re-reads the skills of the current character.
    /// </summary>
    public void Refresh()
    {
        KnownSkills.Clear();
        Buffs.Clear();
        AttackSkills.Clear();

        var session = SessionManager.Current;

        var known = session.Player?.Skills?.KnownSkills;
        if (known != null)
        {
            foreach (var skill in known)
                KnownSkills.Add(new SkillRowViewModel(skill));
        }

        if (session.SkillManager.Buffs != null)
        {
            foreach (var skill in session.SkillManager.Buffs)
                Buffs.Add(new SkillRowViewModel(skill));
        }

        if (session.SkillManager.Skills != null)
        {
            foreach (var group in session.SkillManager.Skills)
            {
                var names = string.Join(", ", group.Value.Select(s => new SkillRowViewModel(s).Name));
                AttackSkills.Add($"{group.Key}: {(string.IsNullOrEmpty(names) ? "—" : names)}");
            }
        }

        OnPropertyChanged(nameof(ImbueSkill));
        OnPropertyChanged(nameof(ResurrectionSkill));
        OnPropertyChanged(nameof(TeleportSkill));
    }

    [RelayCommand]
    private void ApplyAttackSkills() => Run(manager => manager.ApplyAttackSkills());

    [RelayCommand]
    private void ApplyBuffSkills() => Run(manager => manager.ApplyBuffSkills());

    private void Run(System.Action<SkillsManager> action)
    {
        var manager = SkillsPlugin.Instance?.Manager;
        if (manager == null || SessionManager.Current.Player == null)
            return;

        action(manager);
        Refresh();
    }

    private static string Describe(SkillInfo skill) => skill == null ? "—" : new SkillRowViewModel(skill).Name;
}
