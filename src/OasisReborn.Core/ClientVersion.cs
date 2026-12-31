#nullable disable warnings
namespace OasisReborn.Core;

/// <summary>
///     The Silkroad client version the bot talks to. It comes from the settings, so there is one
///     value for the whole application (every session uses the same game client).
/// </summary>
public static class ClientVersion
{
    public static GameClientType ClientType { get; set; } = GameClientType.Global;
}
