using OasisReborn.Core.Objects;

namespace OasisReborn.Core.Plugins;

/// <summary>
///     A botbase drives the character: Training, Lure, Trade or Alchemy.
///     Ported from RSBot.Core.Plugins.IBotbase without the WinForms view members.
/// </summary>
public interface IBotbase
{
    /// <summary>
    ///     The session this botbase drives.
    /// </summary>
    Sessions.BotSession Session { get; set; }

    /// <summary>
    ///     Gets the internal name of the botbase.
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     Gets the area the botbase is working in.
    /// </summary>
    Area Area { get; }

    /// <summary>
    ///     Called every bot tick while the game is ready.
    /// </summary>
    void Tick();

    /// <summary>
    ///     Starts the botbase.
    /// </summary>
    void Start();

    /// <summary>
    ///     Stops the botbase.
    /// </summary>
    void Stop();

    /// <summary>
    ///     Called once when the botbase is registered.
    /// </summary>
    void Register();
}
