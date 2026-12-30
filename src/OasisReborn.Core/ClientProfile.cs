namespace OasisReborn.Core;

/// <summary>
/// Client-version settings the protocol layer reads (string codepages, packet layout).
/// Replaces the static <c>Game.ClientType</c> of OasisBot.
/// </summary>
public static class ClientProfile
{
    /// <summary>The client version currently spoken. Defaults to the global client.</summary>
    public static GameClientType ClientType { get; set; } = GameClientType.Global;
}
