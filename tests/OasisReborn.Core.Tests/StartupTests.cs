using OasisReborn.Core;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine;
using OasisReborn.Engine.Alchemy;
using OasisReborn.Engine.Plugins.General;
using OasisReborn.Engine.Plugins.Party;
using OasisReborn.Engine.Plugins.Skills;
using OasisReborn.Engine.Plugins.Statistics.Stats;
using OasisReborn.Engine.Training.Bundle;
using Xunit;

namespace OasisReborn.Core.Tests;

public class StartupTests
{
    [Fact]
    public void Startup_without_a_silkroad_directory_returns_false_but_registers_handlers_and_the_botbase()
    {
        GlobalConfig.Profile.SilkroadDirectory = string.Empty;

        var ok = Startup.Initialize();

        Assert.False(ok);
        Assert.NotEmpty(SessionManager.Current.Packets.Handlers);
        Assert.NotEmpty(SessionManager.Current.Packets.Hooks);
        Assert.NotNull(Kernel.Bot.Botbase);
    }

    [Fact]
    public void Startup_selects_the_botbase_named_in_the_config()
    {
        var original = GlobalConfig.Profile.Bot.BotbaseName;
        try
        {
            GlobalConfig.Profile.Bot.BotbaseName = "OasisReborn.Engine.Lure";
            GlobalConfig.Save();

            Startup.Initialize();

            Assert.Equal("OasisReborn.Engine.Lure", Kernel.Bot.Botbase?.Name);
        }
        finally
        {
            GlobalConfig.Profile.Bot.BotbaseName = original;
            GlobalConfig.Save();
        }
    }

    [Fact]
    public void Startup_initializes_the_command_manager()
    {
        Startup.Initialize();

        Assert.True(SessionManager.Current.CommandManager.GetCommandDescriptions().Count > 1);
    }

    [Fact]
    public void Startup_gives_the_botbase_its_session()
    {
        Startup.Initialize();

        Assert.Same(SessionManager.Current, Kernel.Bot.Botbase.Session);
    }

    [Fact]
    public void Startup_attaches_the_training_bundles_to_the_session()
    {
        Startup.Initialize();

        Assert.Same(SessionManager.Current, Bundles.Attack.Session);
        Assert.Same(SessionManager.Current, Bundles.Loop.Session);
        Assert.Same(SessionManager.Current, Bundles.Protection.Session);
    }

    [Fact]
    public void Startup_gives_the_skills_plugin_manager_its_session()
    {
        Startup.Initialize();

        Assert.Same(SessionManager.Current, SkillsPlugin.Instance.Manager.Session);
    }

    [Fact]
    public void Startup_gives_the_statistics_calculators_their_session()
    {
        Startup.Initialize();

        Assert.NotEmpty(CalculatorRegistry.Calculators);
        Assert.All(CalculatorRegistry.Calculators, c => Assert.Same(SessionManager.Current, c.Session));
    }

    [Fact]
    public void Startup_gives_the_general_plugin_manager_its_session()
    {
        Startup.Initialize();

        Assert.Same(SessionManager.Current, GeneralPlugin.Instance.Manager.Session);
    }

    [Fact]
    public void Startup_gives_the_command_executors_their_session()
    {
        Startup.Initialize();

        var executor = SessionManager.Current.CommandManager.GetExecutor("start");

        Assert.NotNull(executor);
        Assert.Same(SessionManager.Current, executor.Session);
    }

    [Fact]
    public void Alchemy_botbase_attaches_its_bundles_to_the_session()
    {
        var session = SessionManager.Current;
        var alchemy = new AlchemyBase { Session = session };

        alchemy.Register();

        Assert.Same(session, OasisReborn.Engine.Alchemy.Globals.Botbase.EnhanceBundle.Session);
        Assert.Same(session, OasisReborn.Engine.Alchemy.Globals.Botbase.MagicBundle.Session);
        Assert.Same(session, OasisReborn.Engine.Alchemy.Globals.Botbase.AttributeBundle.Session);
    }

    [Fact]
    public void Startup_gives_the_party_plugin_its_session()
    {
        Startup.Initialize();

        Assert.Same(SessionManager.Current, PartyPlugin.Instance.Manager.Session);
        Assert.Same(SessionManager.Current, OasisReborn.Engine.Plugins.Party.Bundle.Container.AutoParty.Session);
    }

    [Fact]
    public void Startup_gives_the_bot_loop_its_session()
    {
        Startup.Initialize();

        Assert.Same(SessionManager.Current, Kernel.Bot.Session);
    }
}
