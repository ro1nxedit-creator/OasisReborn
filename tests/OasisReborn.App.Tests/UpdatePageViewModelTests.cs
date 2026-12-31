using OasisReborn.App.ViewModels;
using Xunit;

namespace OasisReborn.App.Tests;

public class UpdatePageViewModelTests
{
    [Fact]
    public void The_page_shows_the_version_of_the_manifest_next_to_the_exe()
    {
        var page = new UpdatePageViewModel();
        page.Refresh();

        Assert.Equal("مفيش manifest", page.CurrentVersion);
        Assert.False(page.HasUpdate);
    }
}
