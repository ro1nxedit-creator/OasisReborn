using OasisReborn.App.ViewModels;
using OasisReborn.Core;
using Xunit;

namespace OasisReborn.App.Tests;

public class AccountsPageViewModelTests
{
    [Fact]
    public void Adding_an_account_saves_it_and_lists_it()
    {
        var page = new AccountsPageViewModel();
        page.NewUsername = "tester1";
        page.NewPassword = "secret";

        page.AddAccountCommand.Execute(null);

        Assert.Contains("tester1", page.SavedAccounts);
        Assert.Equal(string.Empty, page.NewUsername);
    }

    [Fact]
    public void Selecting_an_account_makes_it_the_autologin_account()
    {
        var page = new AccountsPageViewModel();
        page.NewUsername = "tester2";
        page.AddAccountCommand.Execute(null);

        page.SelectedAccount = "tester2";

        Assert.Equal("tester2", GlobalConfig.Profile.Bot.AutoLoginAccountUsername);
    }
}
