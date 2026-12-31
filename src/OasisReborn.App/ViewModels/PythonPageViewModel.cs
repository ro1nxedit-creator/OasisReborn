using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Plugins.Python;
using OasisReborn.Plugins.Python.Models;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One Python plugin in the Python page.
/// </summary>
public partial class PythonPluginRowViewModel : ObservableObject
{
    private readonly PythonPluginInfo _info;
    private readonly Func<PythonPluginInfo, bool, Task> _setEnabled;

    public PythonPluginRowViewModel(PythonPluginInfo info, Func<PythonPluginInfo, bool, Task> setEnabled)
    {
        _info = info;
        _setEnabled = setEnabled;
    }

    public string Name => _info.Name ?? _info.FileName ?? "—";

    public string Version => string.IsNullOrEmpty(_info.Version) ? "—" : _info.Version;

    public string Author => string.IsNullOrEmpty(_info.Author) ? "—" : _info.Author;

    public string Description => _info.Description ?? string.Empty;

    public bool IsEnabled
    {
        get => _info.IsEnabled;
        set
        {
            if (_info.IsEnabled == value)
                return;

            _info.IsEnabled = value;
            _ = _setEnabled(_info, value);
            OnPropertyChanged();
        }
    }
}

/// <summary>
///     The Python page: the found Python plugins, their on/off switch, and the plugin log.
/// </summary>
public partial class PythonPageViewModel : ObservableObject
{
    private const int MaxLogLines = 200;

    public ObservableCollection<PythonPluginRowViewModel> Plugins { get; } = new();

    public ObservableCollection<string> Logs { get; } = new();

    public string Summary => Plugins.Count == 0 ? "مفيش Python" : $"{Plugins.Count} plugin";

    public PythonPageViewModel()
    {
        var manager = PythonPlugin.Instance?.Manager;
        if (manager == null)
            return;

        manager.LogAdded += OnLogAdded;
    }

    /// <summary>
    ///     Re-reads the Python plugins the manager found.
    /// </summary>
    public void Refresh()
    {
        Plugins.Clear();

        var manager = PythonPlugin.Instance?.Manager;
        if (manager != null)
        {
            foreach (var info in manager.FoundPlugins)
                Plugins.Add(new PythonPluginRowViewModel(info, (plugin, enabled) => manager.SetEnabledAsync(plugin, enabled)));
        }

        OnPropertyChanged(nameof(Summary));
    }

    [RelayCommand]
    private async Task ReloadAsync()
    {
        var manager = PythonPlugin.Instance?.Manager;
        if (manager == null)
            return;

        await manager.ReloadAsync();
        Refresh();
    }

    private void OnLogAdded(string line)
    {
        Logs.Add(line);

        while (Logs.Count > MaxLogLines)
            Logs.RemoveAt(0);
    }
}
