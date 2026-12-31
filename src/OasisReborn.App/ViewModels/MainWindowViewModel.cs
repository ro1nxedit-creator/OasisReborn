using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The main window: one tab per <see cref="BotSession" /> in <see cref="SessionManager" />,
///     and the sidebar page of the selected section.
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    private readonly Dictionary<SidebarSection, SectionPageViewModel> _sections = new();

    [ObservableProperty]
    private SessionTabViewModel? _selectedSession;

    [ObservableProperty]
    private int _selectedNavIndex;

    [ObservableProperty]
    private object? _currentPage;

    public ObservableCollection<SessionTabViewModel> Sessions { get; } = new();

    public TrainingPageViewModel Training { get; } = new();

    public LogPageViewModel LogPage { get; } = new();

    public AccountsPageViewModel AccountsPage { get; } = new();

    public ChatPageViewModel ChatPage { get; } = new();

    public StatisticsPageViewModel StatisticsPage { get; } = new();

    public QuestPageViewModel QuestPage { get; } = new();

    public SkillsPageViewModel SkillsPage { get; } = new();

    public InventoryPageViewModel InventoryPage { get; } = new();

    public PartyPageViewModel PartyPage { get; } = new();

    public ServerInfoPageViewModel ServerInfoPage { get; } = new();

    public CommandCenterPageViewModel CommandCenterPage { get; } = new();

    public MapPageViewModel MapPage { get; } = new();

    public PythonPageViewModel PythonPage { get; } = new();

    public UpdatePageViewModel UpdatePage { get; } = new();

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
        "اللوج",
        "الحسابات",
        "الشات",
        "الإحصائيات",
        "المهام",
        "المهارات (plugin)",
        "الحقيبة (plugin)",
        "البارتي (plugin)",
        "السيرفرات",
        "مركز الأوامر",
        "الخريطة",
        "Python",
        "التحديث",
    };

    public MainWindowViewModel()
    {
        foreach (var section in System.Enum.GetValues<SidebarSection>())
        {
            if (section != SidebarSection.Training)
                _sections[section] = new SectionPageViewModel(section);
        }

        CurrentPage = Training;

        Refresh();
    }

    [RelayCommand]
    private void NewSession()
    {
        var session = SessionManager.Create($"حساب {SessionManager.Sessions.Count + 1}");
        Startup.InitializeSession(session);

        var tab = new SessionTabViewModel(session);
        Sessions.Add(tab);

        SelectedSession = tab;
        SelectedNavIndex = 9;
    }

    partial void OnSelectedSessionChanged(SessionTabViewModel? value)
    {
        if (value != null)
            SessionManager.Current = value.Session;
    }

    partial void OnSelectedNavIndexChanged(int value)
    {
        CurrentPage = value switch
        {
            0 => Training,
            8 => LogPage,
            9 => AccountsPage,
            10 => ChatPage,
            11 => StatisticsPage,
            12 => QuestPage,
            13 => SkillsPage,
            14 => InventoryPage,
            15 => PartyPage,
            16 => ServerInfoPage,
            17 => CommandCenterPage,
            18 => MapPage,
            19 => PythonPage,
            20 => UpdatePage,
            _ => _sections.TryGetValue((SidebarSection)value, out var page) ? page : Training,
        };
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

        if (CurrentPage is SectionPageViewModel section)
            section.Refresh();

        if (SelectedNavIndex == 9)
            AccountsPage.Refresh();

        if (SelectedNavIndex == 11)
            StatisticsPage.Refresh();

        if (SelectedNavIndex == 12)
            QuestPage.Refresh();

        if (SelectedNavIndex == 13)
            SkillsPage.Refresh();

        if (SelectedNavIndex == 14)
            InventoryPage.Refresh();

        if (SelectedNavIndex == 15)
            PartyPage.Refresh();

        if (SelectedNavIndex == 16)
            ServerInfoPage.Refresh();

        if (SelectedNavIndex == 17)
            CommandCenterPage.Refresh();

        if (SelectedNavIndex == 18)
            MapPage.Refresh();

        if (SelectedNavIndex == 19)
            PythonPage.Refresh();

        if (SelectedNavIndex == 20)
            UpdatePage.Refresh();
    }
}
