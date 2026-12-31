using System.Collections.Generic;
using OasisReborn.App.ViewModels;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Objects.Quests;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.App.Tests;

public class QuestPageViewModelTests
{
    [Fact]
    public void The_page_lists_the_active_quests()
    {
        var session = SessionManager.Current;
        session.Player = new Player(1)
        {
            QuestLog = new QuestLog
            {
                ActiveQuests = new Dictionary<uint, ActiveQuest>
                {
                    [5] = new ActiveQuest { Id = 5, Status = QuestStatus.Initialized },
                },
            },
        };

        var page = new QuestPageViewModel();
        page.Refresh();

        Assert.Single(page.Quests);
        Assert.Equal(5u, page.Quests[0].Id);
        Assert.Equal("Initialized", page.Quests[0].Status);
    }

    [Fact]
    public void The_page_is_empty_without_a_character()
    {
        SessionManager.Current.Player = null;

        var page = new QuestPageViewModel();
        page.Refresh();

        Assert.Empty(page.Quests);
        Assert.Equal("مفيش مهام نشطة", page.Summary);
    }
}
