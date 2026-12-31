using System;
using System.Collections.Generic;
using OasisReborn.Core;
using OasisReborn.Core.Client;
using OasisReborn.Core.Components.Scripting;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.Core.Tests;

public class SessionTests
{
    [Fact]
    public void Switching_the_current_session_switches_what_Game_reads()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");
        first.JoinedServer = "Aurora";
        second.JoinedServer = "Xian";

        SessionManager.Current = first;
        Assert.Equal("Aurora", SessionManager.Current.JoinedServer);
        Assert.Contains(first, SessionManager.Sessions);

        SessionManager.Current = second;
        Assert.Equal("Xian", SessionManager.Current.JoinedServer);
        Assert.Contains(second, SessionManager.Sessions);
    }

    [Fact]
    public void The_client_version_is_shared_by_every_session()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        first.ClientType = GameClientType.Korean;

        Assert.Equal(GameClientType.Korean, second.ClientType);
        Assert.Equal(GameClientType.Korean, ClientVersion.ClientType);
    }

    [Fact]
    public void Every_session_owns_its_own_packet_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.Packets, second.Packets);
    }

    [Fact]
    public void Every_session_owns_its_own_spawn_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.SpawnManager, second.SpawnManager);
    }

    [Fact]
    public void Every_session_owns_its_own_skill_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.SkillManager, second.SkillManager);
    }

    [Fact]
    public void Every_session_owns_its_own_script_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.ScriptManager, second.ScriptManager);
    }

    [Fact]
    public void Every_session_owns_its_own_shopping_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.ShoppingManager, second.ShoppingManager);
    }

    [Fact]
    public void Every_session_owns_its_own_alchemy_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.AlchemyManager, second.AlchemyManager);
    }

    [Fact]
    public void Every_session_owns_its_own_pickup_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.PickupManager, second.PickupManager);
    }

    [Fact]
    public void Every_session_owns_its_own_command_manager()
    {
        var first = SessionManager.Create("A");
        var second = SessionManager.Create("B");

        Assert.NotSame(first.CommandManager, second.CommandManager);
    }

    [Fact]
    public void Session_gives_each_manager_its_session()
    {
        var session = new BotSession();

        Assert.Same(session, session.Packets.Session);
        Assert.Same(session, session.SpawnManager.Session);
        Assert.Same(session, session.SkillManager.Session);
        Assert.Same(session, session.ShoppingManager.Session);
        Assert.Same(session, session.ScriptManager.Session);
        Assert.Same(session, session.AlchemyManager.Session);
        Assert.Same(session, session.PickupManager.Session);
        Assert.Same(session, session.CommandManager.Session);
    }

    [Fact]
    public void Spawned_entities_carry_their_session()
    {
        var session = SessionManager.Create("Entities");
        var entity = new SpawnedEntity { Session = session };

        Assert.Same(session, entity.Session);
    }

    [Fact]
    public void Script_manager_gives_its_commands_the_session()
    {
        var session = new BotSession();
        session.ScriptManager.Initialize();

        Assert.NotEmpty(session.ScriptManager.CommandHandlers);
        Assert.All(session.ScriptManager.CommandHandlers, command => Assert.Same(session, command.Session));

        var extra = new FakeScriptCommand();
        session.ScriptManager.AddCommand(extra);
        Assert.Same(session, extra.Session);
    }

    private sealed class FakeScriptCommand : IScriptCommand
    {
        public string Name => "fake";

        public bool IsBusy => false;

        public Dictionary<string, string> Arguments { get; } = new();

        public BotSession Session { get; set; }

        public bool Execute(string[] arguments = null) => true;

        public void Stop() { }
    }

    [Fact]
    public void Reference_manager_has_a_session()
    {
        var session = new BotSession();
        var manager = new ReferenceManager { Session = session };
        session.ReferenceManager = manager;

        Assert.Same(session, manager.Session);
        Assert.Same(manager, session.ReferenceManager);
    }

    [Fact]
    public void Inventory_items_carry_their_session()
    {
        var session = SessionManager.Create("Items");
        var item = new InventoryItem { Session = session };

        Assert.Same(session, item.Session);
    }

    [Fact]
    public void Starting_a_session_without_game_data_fails_with_a_clear_message()
    {
        var session = new BotSession();

        var error = Assert.Throws<InvalidOperationException>(() => session.Start());

        Assert.Contains("Silkroad directory", error.Message);
    }
}
