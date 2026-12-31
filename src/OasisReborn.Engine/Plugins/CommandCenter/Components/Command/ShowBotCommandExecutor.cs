#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components.Command;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.CommandCenter.Components.Command;

internal class ShowBotCommandExecutor : ICommandExecutor
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public string CommandName => "show";

    public string CommandDescription => "Show the bot window";

    public bool Execute(bool silent)
    {
        if (!silent)
            Session.ShowNotification("[RSBot] Showing bot window");

        EventManager.FireEvent("OnShowBotWindow");

        return true;
    }
}
