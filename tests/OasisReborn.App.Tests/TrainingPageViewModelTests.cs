using OasisReborn.App.ViewModels;
using OasisReborn.Core;
using Xunit;

namespace OasisReborn.App.Tests;

public class TrainingPageViewModelTests
{
    [Fact]
    public void Training_page_follows_the_bot_state()
    {
        Kernel.Bot.Running = false;
        var page = new TrainingPageViewModel();

        Assert.Equal("Start", page.ActionText);
        Assert.Equal("واقف", page.StatusText);

        Kernel.Bot.Running = true;

        Assert.Equal("Stop", page.ActionText);
        Assert.Equal("شغال", page.StatusText);

        Kernel.Bot.Running = false;
    }

    [Fact]
    public void Training_page_lists_the_saved_areas()
    {
        PlayerConfig.Load("TestChar");
        PlayerConfig.Profile.Training.Areas.Add(
            new Core.Config.PlayerConfigProfile.TrainingAreaConfig { Name = "Gate", Radius = 40, IsActive = true }
        );

        var page = new TrainingPageViewModel();
        page.Refresh();

        Assert.NotEmpty(page.Areas);
        Assert.Contains(page.Areas, a => a.StartsWith("Gate"));
        Assert.Equal("Gate", page.AreaName);
    }
}
