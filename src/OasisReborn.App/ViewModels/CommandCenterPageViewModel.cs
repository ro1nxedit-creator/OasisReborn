using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Sessions;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One command in the command center page.
/// </summary>
public partial class CommandRowViewModel : ObservableObject
{
    public CommandRowViewModel(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }

    public string Description { get; }

    [RelayCommand]
    private void Run() => SessionManager.Current.CommandManager.Execute(Name);
}

/// <summary>
///     The command center page: every command the bot knows, and a box to run one by name.
/// </summary>
public partial class CommandCenterPageViewModel : ObservableObject
{
    [ObservableProperty]
    private string _command = string.Empty;

    [ObservableProperty]
    private string _result = string.Empty;

    public ObservableCollection<CommandRowViewModel> Commands { get; } = new();

    public string Summary => Commands.Count == 0 ? "مفيش أوامر" : $"{Commands.Count} أمر";

    /// <summary>
    ///     Re-reads the command list from the session's command manager.
    /// </summary>
    public void Refresh()
    {
        Commands.Clear();

        var descriptions = SessionManager.Current.CommandManager.GetCommandDescriptions();
        if (descriptions != null)
        {
            foreach (var pair in descriptions)
                Commands.Add(new CommandRowViewModel(pair.Key, pair.Value));
        }

        OnPropertyChanged(nameof(Summary));
    }

    [RelayCommand]
    private void RunCommand()
    {
        if (string.IsNullOrWhiteSpace(Command))
            return;

        var name = Command.Trim();
        var success = SessionManager.Current.CommandManager.Execute(name);

        Result = success ? $"تم تنفيذ {name}" : $"الأمر {name} مش موجود";
        Command = string.Empty;
    }
}
