#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components.Command;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class StartCommandExecutor : ICommandExecutor
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public string CommandName => "start";

    public string CommandDescription => "Start the bot";

    public bool Execute(bool silent)
    {
        if (!silent)
            Session.ShowNotification($"[RSBot] Starting bot [{Kernel.Bot?.Botbase?.Name}]");

        Kernel.Bot?.Start();

        return Kernel.Bot?.Running == true;
    }
}
