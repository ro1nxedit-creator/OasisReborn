using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The main window: one tab per account session.
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private SessionTabViewModel? _selectedSession;

    public ObservableCollection<SessionTabViewModel> Sessions { get; } = new();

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
        Sessions.Add(
            new SessionTabViewModel
            {
                Name = "Nora",
                Level = 42,
                State = SessionState.Running,
                StatusText = "Training · شغال",
                LocationText = "Lv 42 · Jangan South Gate",
            }
        );
        Sessions.Add(
            new SessionTabViewModel
            {
                Name = "Sara",
                Level = 35,
                State = SessionState.Connecting,
                StatusText = "Trade · بيعيد الاتصال",
                LocationText = "Lv 35 · Donwhang",
                TargetText = "—",
                HpText = "900 / 1,050",
                MpText = "600 / 700",
                HpPercent = 85,
                MpPercent = 85,
                ExpPerHour = "—",
                Gold = "12,400",
            }
        );
        Sessions.Add(
            new SessionTabViewModel
            {
                Name = "Omar",
                Level = 12,
                State = SessionState.Stopped,
                StatusText = "Lure · واقف",
                LocationText = "Lv 12 · Taklamakan",
                TargetText = "—",
                HpText = "—",
                MpText = "—",
                HpPercent = 0,
                MpPercent = 0,
                ExpPerHour = "—",
                Gold = "3,150",
            }
        );

        SelectedSession = Sessions[0];
    }
}
