#nullable disable warnings
﻿namespace OasisReborn.Core.Components.Command;

public interface ICommandExecutor
{
    /// <summary>The session the command runs in.</summary>
    OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public string CommandName { get; }

    public string CommandDescription { get; }

    public bool Execute(bool silent = false);
}
