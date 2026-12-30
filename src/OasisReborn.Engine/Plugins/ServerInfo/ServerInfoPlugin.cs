#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.ServerInfo;

public class ServerInfoPlugin : IPlugin
{
    public string InternalName => "OasisReborn.Engine.Plugins.ServerInfo";

    public void Initialize()
    {
        Log.Notify("[Server Information] Plugin initialized!");
    }

    public void OnLoadCharacter() { }
}
