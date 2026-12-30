#nullable disable
namespace OasisReborn.Core.Sessions;

/// <summary>
///     Keeps the account sessions. <see cref="Current" /> is the session the ported
///     object layer and the static <see cref="Game" /> facade read.
/// </summary>
public static class SessionManager
{
    private static readonly List<BotSession> _sessions = new();

    private static BotSession _current = Add(new BotSession { Name = "Default" });

    public static IReadOnlyList<BotSession> Sessions => _sessions;

    public static BotSession Current
    {
        get => _current;
        set
        {
            if (value == null)
                return;

            if (!_sessions.Contains(value))
                _sessions.Add(value);

            _current = value;
        }
    }

    /// <summary>
    ///     Creates a session and adds it to the list (does not make it current).
    /// </summary>
    public static BotSession Create(string name)
    {
        var session = new BotSession { Name = name };
        _sessions.Add(session);
        return session;
    }

    private static BotSession Add(BotSession session)
    {
        _sessions.Add(session);
        return session;
    }
}
