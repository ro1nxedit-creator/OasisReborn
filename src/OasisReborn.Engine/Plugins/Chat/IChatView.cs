#nullable disable warnings
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Plugins.Chat;

/// <summary>
///     The chat page surface the chat plugin reports to; the Avalonia page implements it later.
/// </summary>
public interface IChatView
{
    void AppendMessage(string message, string sender, ChatType type);

    void WriteUnique(string text);
}

/// <summary>
///     Default sink used when no UI is attached.
/// </summary>
internal sealed class NullChatView : IChatView
{
    public void AppendMessage(string message, string sender, ChatType type) { }

    public void WriteUnique(string text) { }
}

/// <summary>
///     Holds the view the chat plugin writes to.
/// </summary>
public static class ChatViewSink
{
    public static IChatView View { get; set; } = new NullChatView();
}
