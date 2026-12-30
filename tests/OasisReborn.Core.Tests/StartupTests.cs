using OasisReborn.Core;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine;
using Xunit;

namespace OasisReborn.Core.Tests;

public class StartupTests
{
    [Fact]
    public void Startup_without_a_silkroad_directory_returns_false_but_registers_handlers_and_the_botbase()
    {
        GlobalConfig.Profile.SilkroadDirectory = string.Empty;

        var ok = Startup.Initialize();

        Assert.False(ok);
        Assert.NotEmpty(SessionManager.Current.Packets.Handlers);
        Assert.NotEmpty(SessionManager.Current.Packets.Hooks);
        Assert.NotNull(Kernel.Bot.Botbase);
    }
}
