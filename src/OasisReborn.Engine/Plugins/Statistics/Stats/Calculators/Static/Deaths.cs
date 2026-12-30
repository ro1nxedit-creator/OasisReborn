#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;

namespace OasisReborn.Engine.Plugins.Statistics.Stats.Calculators.Static;

internal class Deaths : IStatisticCalculator
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    private int _deathsCounter;
    public string Name => "Deaths";
    public string Label => LanguageManager.GetLang("Calculators.Deaths.Label");
    public StatisticsGroup Group => StatisticsGroup.Player;
    public string ValueFormat => "{0}";
    public UpdateType UpdateType => UpdateType.Static;

    public object GetValue()
    {
        return _deathsCounter;
    }

    public void Reset()
    {
        _deathsCounter = 0;
    }

    public void Initialize()
    {
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnPlayerDied", OnPlayerDead);
    }

    private void OnPlayerDead()
    {
        if (Kernel.Bot.Running)
            _deathsCounter++;
    }
}
