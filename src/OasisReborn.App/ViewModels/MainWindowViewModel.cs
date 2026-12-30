using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core.Sessions;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The main window: one tab per <see cref="BotSession" /> in <see cref="SessionManager" />.
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private SessionTabViewModel? _selectedSession;

    public ObservableCollection<SessionTabViewModel> Sessions { get; } = new();

    public TrainingPageViewModel Training { get; } = new();

    public ObservableCollection<string> NavItems { get; } = new()
    {
        "التدريب",
        "Lure",
        "Trade",
        "Alchemy",
        "المهارات",
        "الحقيبة",
        "البارتي",
        "الإعدادات",
    };

    public MainWindowViewModel()
    {
        Refresh();
    }

    /// <summary>
    ///     Picks up sessions added to <see cref="SessionManager" /> and re-reads every tab.
    /// </summary>
    public void Refresh()
    {
        foreach (var session in SessionManager.Sessions)
        {
            if (Sessions.All(tab => !ReferenceEquals(tab.Session, session)))
                Sessions.Add(new SessionTabViewModel(session));
        }

        SelectedSession ??= Sessions.FirstOrDefault();

        foreach (var tab in Sessions)
            tab.Refresh();

        Training.Refresh();
    }
}
