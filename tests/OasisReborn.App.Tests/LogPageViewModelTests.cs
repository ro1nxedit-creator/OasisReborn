using System.Linq;
using OasisReborn.App.ViewModels;
using OasisReborn.Core;
using Xunit;

namespace OasisReborn.App.Tests;

public class LogPageViewModelTests
{
    private static LogPageViewModel CreatePage() => new(action => action());

    [Fact]
    public void Log_lines_are_added_to_the_page_with_their_level()
    {
        var page = CreatePage();

        Log.Notify("hello");
        Log.Warn("careful");

        Assert.Contains(page.Lines, l => l.Message == "hello" && l.Level == LogLevel.Notify);
        Assert.Contains(page.Lines, l => l.Message == "careful" && l.Level == LogLevel.Warning);
    }

    [Fact]
    public void Clear_empties_the_lines()
    {
        var page = CreatePage();
        Log.Notify("x");
        Assert.NotEmpty(page.Lines);

        page.ClearCommand.Execute(null);

        Assert.Empty(page.Lines);
    }

    [Fact]
    public void Only_the_last_500_lines_are_kept()
    {
        var page = CreatePage();

        for (var i = 0; i < 520; i++)
            Log.Debug($"line {i}");

        Assert.Equal(500, page.Lines.Count);
        Assert.Equal("line 519", page.Lines.Last().Message);
    }

    [Fact]
    public void Line_colour_follows_the_level()
    {
        Assert.Equal("#e5534b", new LogLineViewModel(LogLevel.Error, "boom").Color);
        Assert.Equal("#d29922", new LogLineViewModel(LogLevel.Warning, "warn").Color);
        Assert.Equal("#8b98a8", new LogLineViewModel(LogLevel.Debug, "dbg").Color);
        Assert.Equal("#e6edf3", new LogLineViewModel(LogLevel.Notify, "ok").Color);
    }
}
