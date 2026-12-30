using OasisReborn.Core;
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
        first.ClientType = GameClientType.Korean;
        second.ClientType = GameClientType.Global;

        SessionManager.Current = first;
        Assert.Equal(GameClientType.Korean, Game.ClientType);
        Assert.Contains(first, SessionManager.Sessions);

        SessionManager.Current = second;
        Assert.Equal(GameClientType.Global, Game.ClientType);
        Assert.Contains(second, SessionManager.Sessions);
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
}
