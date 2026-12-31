using OasisReborn.App.ViewModels;
using OasisReborn.Core;
using OasisReborn.Core.Client;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.App.Tests;

public class SessionTabViewModelTests
{
    [Fact]
    public void Tab_reflects_the_session_state()
    {
        var session = new BotSession { Name = "Nora", State = SessionState.Running };
        var tab = new SessionTabViewModel(session);

        Assert.Equal("Nora", tab.Name);
        Assert.Equal("شغال", tab.StatusText);
        Assert.Equal("#3fb6a8", tab.StateColor);
        Assert.Equal("—", tab.LevelText);
    }

    [Fact]
    public void Tab_reads_the_player_stats()
    {
        // The Player constructor reads its record through the reference manager.
        SessionManager.Current.ReferenceManager = new ReferenceManager();

        var session = new BotSession
        {
            Name = "Nora",
            State = SessionState.Running,
            Player = new Player(1)
            {
                Name = "Nora",
                Level = 42,
                MaximumHealth = 1300,
                Health = 1240,
                MaximumMana = 900,
                Mana = 860,
                Gold = 48230,
            },
        };

        var tab = new SessionTabViewModel(session);

        Assert.Equal("Lv 42", tab.LevelText);
        Assert.Equal("1,240 / 1,300", tab.HpText);
        Assert.Equal("860 / 900", tab.MpText);
        Assert.Equal("48,230", tab.Gold);
        Assert.Equal(1240 * 100.0 / 1300, tab.HpPercent, 3);
    }

    [Fact]
    public void Stopped_session_has_no_player_values()
    {
        var tab = new SessionTabViewModel(new BotSession { Name = "Omar", State = SessionState.Stopped });

        Assert.Equal("واقف", tab.StatusText);
        Assert.Equal("#5b6675", tab.StateColor);
        Assert.Equal("—", tab.HpText);
        Assert.Equal("—", tab.Gold);
        Assert.Equal(0, tab.HpPercent);
    }
}
