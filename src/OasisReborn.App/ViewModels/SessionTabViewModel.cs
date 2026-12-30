using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One account tab in the main window.
/// </summary>
public partial class SessionTabViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = "Nora";

    [ObservableProperty]
    private int _level = 42;

    [ObservableProperty]
    private SessionState _state = SessionState.Running;

    [ObservableProperty]
    private string _statusText = "Training";

    [ObservableProperty]
    private string _locationText = "Lv 42 · Jangan South Gate";

    [ObservableProperty]
    private string _hpText = "1,240 / 1,300";

    [ObservableProperty]
    private string _mpText = "860 / 900";

    [ObservableProperty]
    private double _hpPercent = 95;

    [ObservableProperty]
    private double _mpPercent = 95;

    [ObservableProperty]
    private string _expPerHour = "1.2M";

    [ObservableProperty]
    private string _gold = "48,230";

    [ObservableProperty]
    private string _targetText = "Bandit Archer · 6 m";

    public string LevelText => $"Lv {Level}";

    public string StateColor =>
        State switch
        {
            SessionState.Running => "#3fb6a8",
            SessionState.Connecting => "#d29922",
            SessionState.Error => "#e5534b",
            _ => "#5b6675",
        };

    public ObservableCollection<string> Areas { get; } = new()
    {
        "Jangan South Gate · Lv 40-45",
        "Jangan North Ferry · Lv 38-42",
        "Donwhang South Gate · Lv 45-50",
    };

    public ObservableCollection<string> Log { get; } = new()
    {
        "12:04:11  قتل Bandit Archer — +420 EXP",
        "12:04:05  استخدم HP Potion",
        "12:03:58  لقط 120 Gold",
        "12:03:40  غيّر الهدف: Bandit Archer",
    };

    partial void OnLevelChanged(int value) => OnPropertyChanged(nameof(LevelText));

    partial void OnStateChanged(SessionState value) => OnPropertyChanged(nameof(StateColor));
}
