using System.Linq;
using OasisReborn.App.ViewModels;
using OasisReborn.Core;
using Xunit;

namespace OasisReborn.App.Tests;

public class SectionPageViewModelTests
{
    [Fact]
    public void Settings_page_reads_the_global_config()
    {
        var page = new SectionPageViewModel(SidebarSection.Settings);

        var clientType = page.Rows.First(r => r.Label == "Client type");
        Assert.True(clientType.IsReadOnly);
        Assert.Equal(GlobalConfig.Profile.Bot.ClientType.ToString(), clientType.TextValue);
    }

    [Fact]
    public void Toggling_a_bool_row_writes_it_to_the_player_config()
    {
        PlayerConfig.Load("TestChar");

        var page = new SectionPageViewModel(SidebarSection.Lure);
        var row = page.Rows.First(r => r.Label == "Walk randomly");

        Assert.True(row.IsBool);

        var changed = !row.BoolValue;
        row.BoolValue = changed;

        Assert.Equal(changed, PlayerConfig.Profile.Lure.WalkRandomly);
    }

    [Fact]
    public void Typing_in_a_text_row_writes_it_to_the_player_config()
    {
        PlayerConfig.Load("TestChar");

        var page = new SectionPageViewModel(SidebarSection.Trade);
        var row = page.Rows.First(r => r.Label == "Trace player name");

        Assert.True(row.IsText);

        row.TextValue = "Hunter1";

        Assert.Equal("Hunter1", PlayerConfig.Profile.Trade.TracePlayerName);
    }
}
