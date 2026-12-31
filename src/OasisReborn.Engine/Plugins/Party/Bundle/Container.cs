#nullable disable warnings
﻿using OasisReborn.Engine.Plugins.Party.Bundle.AutoParty;
using OasisReborn.Engine.Plugins.Party.Bundle.Commands;
using OasisReborn.Engine.Plugins.Party.Bundle.PartyMatching;

namespace OasisReborn.Engine.Plugins.Party.Bundle;

internal static class Container
{
    /// <summary>
    ///     Gets or sets the automatic party.
    /// </summary>
    /// <value>
    ///     The automatic party.
    /// </value>
    public static AutoPartyBundle AutoParty { get; set; }

    /// <summary>
    ///     Gets or sets the party matching.
    /// </summary>
    /// <value>
    ///     The party matching.
    /// </value>
    public static PartyMatchingBundle PartyMatching { get; set; }

    /// <summary>
    ///     Gets or sets the party matching.
    /// </summary>
    /// <value>
    ///     The party matching.
    /// </value>
    public static CommandsBundle Commands { get; set; }

    /// <summary>
    ///     Gives the bundles the session they run in.
    /// </summary>
    public static void Attach(OasisReborn.Core.Sessions.BotSession session)
    {
        AutoParty ??= new AutoPartyBundle();
        PartyMatching ??= new PartyMatchingBundle();
        Commands ??= new CommandsBundle();

        AutoParty.Session = session;
        PartyMatching.Session = session;
        Commands.Session = session;
    }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public static void Refresh()
    {
        AutoParty ??= new AutoPartyBundle();
        PartyMatching ??= new PartyMatchingBundle();
        Commands ??= new CommandsBundle();

        AutoParty.Refresh();
        Commands.Refresh();
    }
}
