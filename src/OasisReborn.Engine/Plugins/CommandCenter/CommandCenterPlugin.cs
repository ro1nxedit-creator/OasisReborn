#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.CommandCenter;

public class CommandCenterPlugin : IPlugin
{
    public string InternalName => "OasisReborn.Engine.Plugins.CommandCenter";
    public static CommandCenterPlugin Instance { get; private set; }
    public CommandCenterManager Manager { get; private set; }

    public void Initialize()
    {
        Instance = this;
        Manager = new CommandCenterManager();
        Log.Notify("[Command Center] Plugin initialized!");
    }

    public void OnLoadCharacter() { }
}
