using OasisReborn.App.ViewModels;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.App.Tests;

public class PartyPageViewModelTests
{
    [Fact]
    public void The_page_is_empty_without_a_party()
    {
        SessionManager.Current.Party = null;

        var page = new PartyPageViewModel();
        page.Refresh();

        Assert.Empty(page.Members);
        Assert.Equal("مفيش بارتي", page.Summary);
    }
}
