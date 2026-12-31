using OasisReborn.App.ViewModels;
using Xunit;

namespace OasisReborn.App.Tests;

public class PythonPageViewModelTests
{
    [Fact]
    public void The_page_is_empty_when_the_python_plugin_is_not_loaded()
    {
        var page = new PythonPageViewModel();
        page.Refresh();

        Assert.Empty(page.Plugins);
        Assert.Equal("مفيش Python", page.Summary);
    }
}
