using OasisReborn.App.ViewModels;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.App.Tests;

public class MapPageViewModelTests
{
    [Fact]
    public void The_page_is_empty_without_a_character()
    {
        SessionManager.Current.Player = null;

        var page = new MapPageViewModel();
        page.Refresh();

        Assert.Empty(page.Entities);
        Assert.Equal("مفيش شخصية", page.PositionText);
    }
}
