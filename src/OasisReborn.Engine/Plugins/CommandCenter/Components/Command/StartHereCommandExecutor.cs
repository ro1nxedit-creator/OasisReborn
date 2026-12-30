#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Components.Command;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class StartHereCommandExecutor : ICommandExecutor
{
    public string CommandName => "here";

    public string CommandDescription => "Set training area and start bot";

    public bool Execute(bool silent)
    {
        if (!silent)
            Game.ShowNotification("[RSBot] Starting bot at the current location");

        return Game.CommandManager.Execute("area", true) && Game.CommandManager.Execute("start", true);
    }
}
