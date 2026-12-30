#nullable disable warnings
﻿using OasisReborn.Core;
using OasisReborn.Core.Components;

namespace OasisReborn.Engine.Plugins.Statistics.Stats.Calculators.Static;

internal class LevelUps : IStatisticCalculator
{
    public OasisReborn.Core.Sessions.BotSession Session { get; set; }

    /// <summary>
    ///     The initial value
    /// </summary>
    private uint _initialValue;

    /// <inheritdoc />
    public string Name => "LevelUps";

    /// <inheritdoc />
    public string Label => LanguageManager.GetLang("Calculators.LevelUps.Label");

    /// <inheritdoc />
    public StatisticsGroup Group => StatisticsGroup.Player;

    /// <inheritdoc />
    public string ValueFormat => "{0}";

    /// <inheritdoc />
    public UpdateType UpdateType => UpdateType.Static;

    /// <inheritdoc />
    public object GetValue()
    {
        if (!Session.Ready)
            return 0;

        return Session.Player.Level - (double)_initialValue;
    }

    /// <inheritdoc />
    public void Reset()
    {
        if (!Session.Ready)
            return;

        _initialValue = Session.Player.Level;
    }

    /// <inheritdoc />
    public void Initialize() { }
}
