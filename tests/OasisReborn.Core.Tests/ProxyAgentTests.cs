using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;
using OasisReborn.Core.Agent;
using OasisReborn.Core.Network;
using Xunit;

namespace OasisReborn.Core.Tests;

public class ProxyAgentTests
{
    [Fact]
    public async Task AttachAgent_connects_to_the_agent_pipe_and_pings_it()
    {
        var processId = 5151;

        await using var server = new NamedPipeServerStream(
            AgentClient.GetPipeName(processId),
            PipeDirection.InOut,
            1,
            PipeTransmissionMode.Byte,
            PipeOptions.Asynchronous
        );

        var serving = Task.Run(async () =>
        {
            await server.WaitForConnectionAsync();

            var command = new byte[4];
            await ReadExactAsync(server, command);
            Assert.Equal(AgentClient.CommandPing, BinaryPrimitives.ReadUInt32LittleEndian(command));

            var reply = new byte[8];
            BinaryPrimitives.WriteUInt32LittleEndian(reply, AgentClient.StatusOk);
            BinaryPrimitives.WriteUInt32LittleEndian(reply.AsSpan(4), 4);
            await server.WriteAsync(reply);
            await server.WriteAsync("PONG"u8.ToArray());
            await server.FlushAsync();
        });

        using var proxy = new Proxy(new PacketManager());

        Assert.True(proxy.AttachAgent(processId));
        Assert.NotNull(proxy.Agent);

        await serving;

        proxy.DetachAgent();
        Assert.Null(proxy.Agent);
    }

    [Fact]
    public void AttachAgent_without_an_agent_returns_false()
    {
        using var proxy = new Proxy(new PacketManager());

        Assert.False(proxy.AttachAgent(987654));
        Assert.Null(proxy.Agent);
    }

    private static async Task ReadExactAsync(Stream stream, byte[] buffer)
    {
        var read = 0;
        while (read < buffer.Length)
        {
            var count = await stream.ReadAsync(buffer.AsMemory(read));
            if (count == 0)
                throw new EndOfStreamException();

            read += count;
        }
    }
}
