using OasisReborn.App.ViewModels;
using OasisReborn.Engine;
using Xunit;

namespace OasisReborn.App.Tests;

public class StatisticsPageViewModelTests
{
    [Fact]
    public void The_page_lists_every_calculator_the_plugin_registered()
    {
        Startup.Initialize();

        var page = new StatisticsPageViewModel();

        Assert.NotEmpty(page.Rows);
        page.Refresh();
        Assert.All(page.Rows, row => Assert.False(string.IsNullOrWhiteSpace(row.Value)));
    }
}
