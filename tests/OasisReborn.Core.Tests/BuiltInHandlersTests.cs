using OasisReborn.Core.Network;
using Xunit;

namespace OasisReborn.Core.Tests;

public class BuiltInHandlersTests
{
    [Fact]
    public void Register_adds_every_built_in_handler_to_the_manager()
    {
        var manager = new PacketManager();

        var count = BuiltInHandlers.Register(manager);

        Assert.Equal(94, count);
        Assert.Equal(94, manager.Handlers.Count);
    }

    [Fact]
    public void Every_built_in_handler_has_an_opcode()
    {
        var manager = new PacketManager();
        BuiltInHandlers.Register(manager);

        Assert.DoesNotContain(manager.Handlers, h => h.Opcode == 0);
    }
}
