namespace OasisReborn.Core;

/// <summary>
/// Lifecycle state of one account session (one tab in the UI).
/// </summary>
public enum SessionState
{
    Stopped,
    Connecting,
    Running,
    Error,
}
