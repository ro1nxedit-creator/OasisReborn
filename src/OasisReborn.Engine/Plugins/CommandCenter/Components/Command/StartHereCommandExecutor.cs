#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Components.Command;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class StartHereCommandExecutor : ICommandExecutor
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public string CommandName => "here";

    public string CommandDescription => "Set training area and start bot";

    public bool Execute(bool silent)
    {
        if (!silent)
            Session.ShowNotification("[RSBot] Starting bot at the current location");

        return Session.CommandManager.Execute("area", true) && Session.CommandManager.Execute("start", true);
    }
}
