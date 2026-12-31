using System;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Objects;
using OasisReborn.Engine.Plugins.Chat;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One line in the chat page.
/// </summary>
public sealed class ChatLineViewModel
{
    public ChatLineViewModel(string message, string sender, ChatType type)
    {
        Sender = sender;
        Message = message;
        TimeText = DateTime.Now.ToString("HH:mm:ss");
        Color =
            type switch
            {
                ChatType.Notice => "#d29922",
                ChatType.Global => "#3fb6a8",
                ChatType.Private => "#8b98a8",
                ChatType.Party => "#7aa2f7",
                _ => "#e6edf3",
            };
    }

    public string Sender { get; }

    public string Message { get; }

    public string TimeText { get; }

    public string Color { get; }
}

/// <summary>
///     The chat page: the messages the chat plugin reports to <see cref="ChatViewSink" />, and the
///     box that sends a new message.
/// </summary>
public partial class ChatPageViewModel : ObservableObject, IChatView
{
    private const int MaxLines = 300;

    private readonly System.Action<System.Action> _post;

    [ObservableProperty]
    private string _message = string.Empty;

    [ObservableProperty]
    private string _receiver = string.Empty;

    [ObservableProperty]
    private bool _isWhisper;

    [ObservableProperty]
    private bool _isGlobal;

    public ObservableCollection<ChatLineViewModel> Lines { get; } = new();

    public ChatPageViewModel()
        : this(action => Dispatcher.UIThread.Post(action)) { }

    /// <summary>
    ///     <paramref name="post" /> runs an update on the UI thread (tests pass a synchronous one).
    /// </summary>
    public ChatPageViewModel(System.Action<System.Action> post)
    {
        _post = post;
        ChatViewSink.View = this;
    }

    public void AppendMessage(string message, string sender, ChatType type) =>
        _post(() => Add(message, sender, type));

    public void WriteUnique(string text) => _post(() => Add(text, "Notice", ChatType.Notice));

    [RelayCommand]
    private void Send()
    {
        if (string.IsNullOrWhiteSpace(Message))
            return;

        var type =
            IsWhisper ? ChatType.Private
            : IsGlobal ? ChatType.Global
            : ChatType.All;

        ChatManager.Send(type, Message, IsWhisper ? Receiver : null);

        Message = string.Empty;
    }

    [RelayCommand]
    private void Clear() => Lines.Clear();

    private void Add(string message, string sender, ChatType type)
    {
        Lines.Add(new ChatLineViewModel(message, sender, type));

        while (Lines.Count > MaxLines)
            Lines.RemoveAt(0);
    }
}
