using OasisReborn.App.ViewModels;
using OasisReborn.Core.Objects;
using Xunit;

namespace OasisReborn.App.Tests;

public class ChatPageViewModelTests
{
    [Fact]
    public void Chat_view_receives_the_messages_the_plugin_reports()
    {
        var page = new ChatPageViewModel(action => action());

        page.AppendMessage("hello", "Nora", ChatType.All);
        page.WriteUnique("A unique monster appeared");

        Assert.Equal(2, page.Lines.Count);
        Assert.Equal("hello", page.Lines[0].Message);
        Assert.Equal("Nora", page.Lines[0].Sender);
        Assert.Equal("A unique monster appeared", page.Lines[1].Message);
    }

    [Fact]
    public void Clear_removes_every_line()
    {
        var page = new ChatPageViewModel(action => action());
        page.AppendMessage("hello", "Nora", ChatType.All);

        page.ClearCommand.Execute(null);

        Assert.Empty(page.Lines);
    }
}
