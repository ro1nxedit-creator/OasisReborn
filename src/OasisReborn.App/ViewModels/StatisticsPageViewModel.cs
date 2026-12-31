using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Engine.Plugins.Statistics.Stats;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One statistics row: the calculator's label and its current value.
/// </summary>
public partial class StatisticRowViewModel : ObservableObject
{
    private readonly IStatisticCalculator _calculator;

    [ObservableProperty]
    private string _value = "—";

    internal StatisticRowViewModel(IStatisticCalculator calculator)
    {
        _calculator = calculator;
    }

    public string Label => _calculator.Label;

    public string Group => _calculator.Group.ToString();

    /// <summary>
    ///     Re-reads the value from the calculator.
    /// </summary>
    public void Refresh()
    {
        try
        {
            Value = string.Format(_calculator.ValueFormat, _calculator.GetValue());
        }
        catch
        {
            Value = "—";
        }
    }

    public void Reset() => _calculator.Reset();
}

/// <summary>
///     The Statistics page: one row per calculator the statistics plugin registered.
/// </summary>
public partial class StatisticsPageViewModel : ObservableObject
{
    public ObservableCollection<StatisticRowViewModel> Rows { get; } = new();

    public StatisticsPageViewModel()
    {
        var calculators = CalculatorRegistry.Calculators;
        if (calculators == null)
            return;

        foreach (var calculator in calculators)
            Rows.Add(new StatisticRowViewModel(calculator));
    }

    public void Refresh()
    {
        foreach (var row in Rows)
            row.Refresh();
    }

    [RelayCommand]
    private void Reset()
    {
        foreach (var row in Rows)
            row.Reset();
    }
}
