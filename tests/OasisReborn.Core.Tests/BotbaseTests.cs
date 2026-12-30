using OasisReborn.Core.Plugins;
using Xunit;

namespace OasisReborn.Core.Tests;

public class BotbaseTests
{
    [Fact]
    public void Engine_ships_the_four_botbases()
    {
        var botbases = typeof(OasisReborn.Engine.Training.TrainingBase)
            .Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(IBotbase).IsAssignableFrom(t))
            .ToList();

        Assert.Equal(4, botbases.Count);
        Assert.Contains(botbases, t => t.Name == "TrainingBase");
        Assert.Contains(botbases, t => t.Name == "LureBotbase");
        Assert.Contains(botbases, t => t.Name == "TradeBase");
        Assert.Contains(botbases, t => t.Name == "AlchemyBase");
    }

    [Fact]
    public void Engine_ships_thirteen_plugins()
    {
        var plugins = typeof(OasisReborn.Engine.Training.TrainingBase)
            .Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(IPlugin).IsAssignableFrom(t))
            .ToList();

        Assert.Equal(13, plugins.Count);
    }
}
