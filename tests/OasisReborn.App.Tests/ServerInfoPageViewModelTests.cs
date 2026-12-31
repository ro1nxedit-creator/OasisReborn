using System.Collections.Generic;
using OasisReborn.App.ViewModels;
using OasisReborn.Engine.Plugins.General.Components;
using OasisReborn.Engine.Plugins.General.Models;
using Xunit;

namespace OasisReborn.App.Tests;

public class ServerInfoPageViewModelTests
{
    [Fact]
    public void The_page_lists_the_servers_the_login_server_sent()
    {
        Serverlist.Servers = new List<Server>
        {
            new Server { Id = 1, Name = "Xian", CurrentCapacity = 120, MaxCapacity = 500, Status = true, State = "New" },
        };

        var page = new ServerInfoPageViewModel();
        page.Refresh();

        Assert.Single(page.Servers);
        Assert.Equal("Xian", page.Servers[0].Name);
        Assert.Equal("120 / 500", page.Servers[0].Capacity);
        Assert.Equal("متاح", page.Servers[0].Status);
    }

    [Fact]
    public void The_page_is_empty_without_a_server_list()
    {
        Serverlist.Servers = null;

        var page = new ServerInfoPageViewModel();
        page.Refresh();

        Assert.Empty(page.Servers);
        Assert.Equal("مفيش سيرفرات", page.Summary);
    }
}
