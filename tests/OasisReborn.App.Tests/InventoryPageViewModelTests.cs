using OasisReborn.App.ViewModels;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.App.Tests;

public class InventoryPageViewModelTests
{
    [Fact]
    public void The_page_is_empty_without_a_character()
    {
        SessionManager.Current.Player = null;

        var page = new InventoryPageViewModel();
        page.Refresh();

        Assert.Empty(page.Items);
        Assert.Equal("مفيش حقيبة", page.Summary);
    }
}
