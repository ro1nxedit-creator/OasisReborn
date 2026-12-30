using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core;
using OasisReborn.Core.Sessions;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One account tab in the main window, backed by a <see cref="BotSession" />.
/// </summary>
public partial class SessionTabViewModel : ObservableObject
{
    public SessionTabViewModel(BotSession session)
    {
        Session = session;
    }

    public BotSession Session { get; }

    public string Name => Session.Name;

    public string LevelText => Session.Player != null ? $"Lv {Session.Player.Level}" : "—";

    public string StateColor =>
        Session.State switch
        {
            SessionState.Running => "#3fb6a8",
            SessionState.Connecting => "#d29922",
            SessionState.Error => "#e5534b",
            _ => "#5b6675",
        };

    public string StatusText =>
        Session.State switch
        {
            SessionState.Running => "شغال",
            SessionState.Connecting => "بيحاول يتصل",
            SessionState.Error => "خطأ",
            _ => "واقف",
        };

    public string LocationText =>
        Session.Player != null ? $"Lv {Session.Player.Level} · {Session.JoinedServer ?? "—"}" : "مفيش شخصية";

    public string HpText =>
        Session.Player != null
            ? $"{Session.Player.Health.ToString("N0", CultureInfo.InvariantCulture)} / {Session.Player.MaximumHealth.ToString("N0", CultureInfo.InvariantCulture)}"
            : "—";

    public string MpText =>
        Session.Player != null
            ? $"{Session.Player.Mana.ToString("N0", CultureInfo.InvariantCulture)} / {Session.Player.MaximumMana.ToString("N0", CultureInfo.InvariantCulture)}"
            : "—";

    public double HpPercent =>
        Session.Player is { MaximumHealth: > 0 }
            ? Session.Player.Health * 100.0 / Session.Player.MaximumHealth
            : 0;

    public double MpPercent =>
        Session.Player is { MaximumMana: > 0 } ? Session.Player.Mana * 100.0 / Session.Player.MaximumMana : 0;

    public string ExpPerHour => "—";

    public string Gold =>
        Session.Player != null ? Session.Player.Gold.ToString("N0", CultureInfo.InvariantCulture) : "—";

    public string TargetText => Game.SelectedEntity != null ? $"Target #{Game.SelectedEntity.UniqueId}" : "—";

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
    };

    /// <summary>
    ///     Re-reads every value from the session and notifies the bindings.
    /// </summary>
    public void Refresh() => OnPropertyChanged(string.Empty);
}
