using System;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One line in the log page.
/// </summary>
public sealed class LogLineViewModel
{
    public LogLineViewModel(LogLevel level, string message)
    {
        Level = level;
        Message = message;
        TimeText = DateTime.Now.ToString("HH:mm:ss");
    }

    public LogLevel Level { get; }

    public string Message { get; }

    public string TimeText { get; }

    public string Color =>
        Level switch
        {
            LogLevel.Error or LogLevel.Fatal => "#e5534b",
            LogLevel.Warning => "#d29922",
            LogLevel.Debug => "#8b98a8",
            _ => "#e6edf3",
        };
}

/// <summary>
///     The Log page: every line written through <see cref="Log" />, newest last.
/// </summary>
public partial class LogPageViewModel : ObservableObject
{
    private const int MaxLines = 500;

    private readonly Action<Action> _post;

    public ObservableCollection<LogLineViewModel> Lines { get; } = new();

    public LogPageViewModel()
        : this(action => Dispatcher.UIThread.Post(action)) { }

    /// <summary>
    ///     <paramref name="post" /> runs an update on the UI thread (tests pass a synchronous one).
    /// </summary>
    public LogPageViewModel(Action<Action> post)
    {
        _post = post;
        Log.MessageLogged += OnMessageLogged;
    }

    private void OnMessageLogged(LogLevel level, string message) => _post(() => Append(level, message));

    private void Append(LogLevel level, string message)
    {
        Lines.Add(new LogLineViewModel(level, message));

        while (Lines.Count > MaxLines)
            Lines.RemoveAt(0);
    }

    [RelayCommand]
    private void Clear() => Lines.Clear();
}
