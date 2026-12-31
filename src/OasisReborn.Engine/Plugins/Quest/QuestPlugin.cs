#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Plugins.Quest;

public class QuestPlugin : IPlugin
{
    public string InternalName => "OasisReborn.Engine.Plugins.QuestLog";
    public static QuestPlugin Instance { get; private set; }
    public QuestManager Manager { get; private set; }

    public void Initialize()
    {
        Instance = this;
        Manager = new QuestManager { Session = OasisReborn.Core.Sessions.SessionManager.Current };
    }

    public void OnLoadCharacter() { }
}
