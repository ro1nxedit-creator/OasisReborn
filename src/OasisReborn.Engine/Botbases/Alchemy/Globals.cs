#nullable disable warnings
﻿using OasisReborn.Engine.Alchemy.Bot;

namespace OasisReborn.Engine.Alchemy;

internal class Globals
{
    #region Properties

    /// <summary>
    ///     Gets or sets the view
    /// </summary>
    /// <value>
    ///     The view.
    /// </value>
    public static IAlchemyView View { get; set; } = new NullAlchemyView();

    /// <summary>
    ///     Gets or sets the bot base
    /// </summary>
    public static Botbase Botbase { get; set; }

    #endregion Properties
}
