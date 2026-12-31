#nullable disable warnings
﻿using OasisReborn.Engine.Alchemy.Bot;
using OasisReborn.Engine.Alchemy.Subscriber;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Plugins;

namespace OasisReborn.Engine.Alchemy;

public class AlchemyBase : IBotbase
{
        public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    public static bool IsActive => Kernel.Bot.Running && Kernel.Bot.Botbase.Name == "OasisReborn.Engine.Alchemy";

    public string Name => "OasisReborn.Engine.Alchemy";

    public Area Area => new();

    public void Start()
    {
        Globals.Botbase?.Start();

        Log.AppendFormat(LogLevel.Debug, "[Alchemy] Starting automated alchemy...");
    }

    public void Stop()
    {
        if (Globals.Botbase != null)
            Globals.Botbase.Stop();

        Log.AppendFormat(LogLevel.Debug, "[Alchemy] Stopped automated alchemy");
    }

    public void Register()
    {
        Initialize();

        Log.Debug("[Alchemy] Botbase registered to the kernel!");
    }

    public void Tick()
    {
        if (!Globals.View.IsRefreshing && !Session.AlchemyManager.IsFusing)
            Globals.Botbase.Tick();
    }

    public void Initialize()
    {
        AlchemyEventsSubscriber.Session = Session;
        AlchemyEventsSubscriber.Subscribe();
        Globals.Botbase = new Botbase();
        Globals.Botbase.Attach(Session);
        Helper.AlchemyItemHelper.Session = Session;

        Log.AppendFormat(LogLevel.Notify, "[Alchemy] Initialized botbase");
    }
}
