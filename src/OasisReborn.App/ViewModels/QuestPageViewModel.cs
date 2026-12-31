using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Objects.Quests;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Plugins.Quest;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One active quest in the quest page.
/// </summary>
public partial class QuestRowViewModel : ObservableObject
{
    private readonly System.Action<uint> _abandon;

    public QuestRowViewModel(ActiveQuest quest, System.Action<uint> abandon)
    {
        _abandon = abandon;

        Id = quest.Id;
        Name = GetName(quest);
        Status = quest.Status.ToString();
        Objectives = FormatObjectives(quest);
    }

    public uint Id { get; }

    public string Name { get; }

    public string Status { get; }

    public string Objectives { get; }

    [RelayCommand]
    private void Abandon() => _abandon(Id);

    private static string GetName(ActiveQuest quest)
    {
        try
        {
            return quest.Quest?.GetTranslatedName() ?? $"Quest {quest.Id}";
        }
        catch
        {
            return $"Quest {quest.Id}";
        }
    }

    private static string FormatObjectives(ActiveQuest quest)
    {
        if (quest.Objectives == null || quest.Objectives.Length == 0)
            return "—";

        return string.Join(", ", quest.Objectives.Select(o => o.NameStrId).Where(n => !string.IsNullOrEmpty(n)));
    }
}

/// <summary>
///     The quest page: the active quests of the current character, with an abandon button.
/// </summary>
public partial class QuestPageViewModel : ObservableObject
{
    public ObservableCollection<QuestRowViewModel> Quests { get; } = new();

    public string Summary => Quests.Count == 0 ? "مفيش مهام نشطة" : $"{Quests.Count} مهمة نشطة";

    /// <summary>
    ///     Re-reads the active quests from the current session.
    /// </summary>
    public void Refresh()
    {
        Quests.Clear();

        var log = SessionManager.Current.Player?.QuestLog;
        if (log?.ActiveQuests == null)
        {
            OnPropertyChanged(nameof(Summary));
            return;
        }

        foreach (var quest in log.ActiveQuests.Values)
            Quests.Add(new QuestRowViewModel(quest, Abandon));

        OnPropertyChanged(nameof(Summary));
    }

    private void Abandon(uint questId)
    {
        if (SessionManager.Current.Player?.QuestLog == null)
            return;

        QuestPlugin.Instance?.Manager?.AbandonQuest(questId);

        Refresh();
    }
}
