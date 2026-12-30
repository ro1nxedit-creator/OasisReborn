namespace OasisReborn.Core.Plugins;

/// <summary>
///     A plugin adds a feature page to the bot (chat, skills, party, statistics, ...).
///     Ported from RSBot.Core.Plugins.IPlugin without the WinForms view members.
/// </summary>
public interface IPlugin
{
    /// <summary>
    ///     Gets the internal name of the plugin. It should be unique.
    /// </summary>
    string InternalName { get; }

    /// <summary>
    ///     Initializes this instance.
    /// </summary>
    void Initialize();

    /// <summary>
    ///     Initializes the objects once a character is loaded.
    /// </summary>
    void OnLoadCharacter();
}
