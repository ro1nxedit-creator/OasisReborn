using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Engine;
using Xunit;

namespace OasisReborn.Core.Tests;

public class GameClientLauncherTests
{
    [Fact]
    public async Task Launcher_without_a_silkroad_directory_returns_false()
    {
        GlobalConfig.Profile.SilkroadDirectory = string.Empty;
        GlobalConfig.Profile.SilkroadExecutable = string.Empty;

        var launcher = new GameClientLauncher();

        Assert.False(launcher.IsRunning);
        Assert.False(await launcher.Start());
    }

    [Fact]
    public void Startup_installs_the_game_client_launcher()
    {
        Startup.Initialize();

        Assert.IsType<GameClientLauncher>(ClientManager.Launcher);
    }
}
