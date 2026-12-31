using System;
using System.IO;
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

    [Fact]
    public void The_client_path_falls_back_to_sro_client_exe()
    {
        var directory = Path.Combine(Path.GetTempPath(), "oasis-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            File.WriteAllText(Path.Combine(directory, "sro_client.exe"), string.Empty);

            Assert.Equal(
                Path.Combine(directory, "sro_client.exe"),
                GameClientLauncher.ResolveClientPath(directory, string.Empty)
            );
            Assert.Null(GameClientLauncher.ResolveClientPath(directory, "missing.exe"));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
