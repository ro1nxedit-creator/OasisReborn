#nullable disable warnings
﻿using OasisReborn.Engine.Training.Bot;

namespace OasisReborn.Engine.Training;

internal static class Container
{
    /// <summary>
    ///     Gets or sets the bot.
    /// </summary>
    /// <value>
    ///     The bot.
    /// </value>
    public static Botbase Bot { get; set; }

    /// <summary>
    ///     Gets or sets the lock.
    /// </summary>
    /// <value>
    ///     The lock.
    /// </value>
    public static object Lock { get; set; }
}
