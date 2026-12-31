using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Training;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The Training page: the active training area and the start/stop control.
/// </summary>
public partial class TrainingPageViewModel : ObservableObject
{
    private static BotSession Session => SessionManager.Current;

    public bool IsRunning => Kernel.Bot.Running;

    public string ActionText => IsRunning ? "Stop" : "Start";

    public string StatusText => IsRunning ? "شغال" : "واقف";

    public string AreaName => ActiveArea?.Name ?? "مفيش منطقة";

    public string AreaPositionText =>
        ActiveArea == null
            ? "—"
            : string.Format(CultureInfo.InvariantCulture, "X {0:0} · Y {1:0} · R {2}", ActiveArea.X, ActiveArea.Y, ActiveArea.Radius);

    public ObservableCollection<string> Areas { get; } = new();

    private static Core.Config.PlayerConfigProfile.TrainingAreaConfig? ActiveArea =>
        PlayerConfig.Profile.Training.Areas.FirstOrDefault(a => a.IsActive);

    [RelayCommand]
    private void Toggle()
    {
        if (Kernel.Bot.Running)
            Kernel.Bot.Stop();
        else
            Kernel.Bot.Start();
    }

    [RelayCommand]
    private void SetAreaHere()
    {
        var position = Session.Player?.Position;
        if (position == null)
            return;

        TrainingManager.ApplyTrainingArea(
            position.Value.XOffset,
            position.Value.YOffset,
            position.Value.Region.Id
        );
    }

    /// <summary>
    ///     Re-reads the training config and the bot state.
    /// </summary>
    public void Refresh()
    {
        Areas.Clear();
        foreach (var area in PlayerConfig.Profile.Training.Areas)
            Areas.Add($"{area.Name} · R {area.Radius}");

        OnPropertyChanged(string.Empty);
    }
}
