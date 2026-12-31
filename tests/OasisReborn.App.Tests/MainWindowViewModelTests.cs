using OasisReborn.App.ViewModels;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.App.Tests;

public class MainWindowViewModelTests
{
    [Fact]
    public void The_plus_button_creates_a_new_session_tab()
    {
        var vm = new MainWindowViewModel();
        var before = SessionManager.Sessions.Count;

        vm.NewSessionCommand.Execute(null);

        Assert.Equal(before + 1, SessionManager.Sessions.Count);
        Assert.Equal(SessionManager.Sessions.Count, vm.Sessions.Count);
        Assert.NotNull(vm.SelectedSession);
        Assert.Same(vm.SelectedSession.Session, SessionManager.Current);
    }

    [Fact]
    public void Switching_the_tab_switches_the_current_session()
    {
        var vm = new MainWindowViewModel();
        vm.NewSessionCommand.Execute(null);

        var first = vm.Sessions[0];
        vm.SelectedSession = first;

        Assert.Same(first.Session, SessionManager.Current);
    }
}
