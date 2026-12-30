#nullable disable warnings
﻿using System.Collections.Generic;
using OasisReborn.Engine.Plugins.General.Components;
using OasisReborn.Engine.Plugins.General.Models;

namespace OasisReborn.Engine.Plugins.ServerInfo
{
    public class ServerInfoManager
    {
        public static List<Server> GetServers()
        {
            return Serverlist.Servers;
        }
    }
}
