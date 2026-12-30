#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components.Command;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class StopCommandExecutor : ICommandExecutor
{
    public string CommandName => "stop";

    public string CommandDescription => "Stop the bot";

    public bool Execute(bool silent)
    {
        if (!silent)
            Game.ShowNotification($"[RSBot] Stopping bot [{Kernel.Bot?.Botbase?.Name}]");

        Kernel.Bot?.Stop();

        return Kernel.Bot?.Running == false;
    }
}
