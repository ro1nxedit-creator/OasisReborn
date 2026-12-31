using OasisReborn.App.ViewModels;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine;
using Xunit;

namespace OasisReborn.App.Tests;

public class CommandCenterPageViewModelTests
{
    [Fact]
    public void The_page_lists_the_commands_the_command_manager_knows()
    {
        Startup.Initialize();

        var page = new CommandCenterPageViewModel();
        page.Refresh();

        Assert.NotEmpty(page.Commands);
        Assert.Contains(page.Commands, row => row.Name == "start");
    }
}
