using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;
using OasisReborn.Core.Agent;
using Xunit;

namespace OasisReborn.Core.Tests;

public class AgentClientTests
{
    [Fact]
    public async Task Ping_and_read_memory_round_trip_over_the_pipe()
    {
        var processId = 4242;
        var memory = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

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

            Assert.Equal(AgentClient.CommandPing, await ReadCommandAsync(server));
            await ReplyAsync(server, AgentClient.StatusOk, "PONG"u8.ToArray());

            Assert.Equal(AgentClient.CommandReadMemory, await ReadCommandAsync(server));

            var arguments = new byte[12];
            await ReadExactAsync(server, arguments);
            var size = (int)BinaryPrimitives.ReadUInt32LittleEndian(arguments.AsSpan(8));

            await ReplyAsync(server, AgentClient.StatusOk, memory.AsSpan(0, size).ToArray());
        });

        using var client = new AgentClient(processId, 5000);

        Assert.True(client.Ping());
        Assert.Equal(memory, client.ReadMemory(0x1000, 8));

        await serving;
    }

    [Fact]
    public async Task Write_memory_sends_the_address_and_the_bytes()
    {
        var processId = 4243;
        var payload = new byte[] { 9, 8, 7 };
        ulong writtenAddress = 0;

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

            Assert.Equal(AgentClient.CommandWriteMemory, await ReadCommandAsync(server));

            var arguments = new byte[12 + payload.Length];
            await ReadExactAsync(server, arguments);
            writtenAddress = BinaryPrimitives.ReadUInt64LittleEndian(arguments);

            await ReplyAsync(server, AgentClient.StatusOk, Array.Empty<byte>());
        });

        using var client = new AgentClient(processId, 5000);
        client.WriteMemory(0x2000, payload);

        await serving;

        Assert.Equal(0x2000UL, writtenAddress);
    }

    private static async Task<uint> ReadCommandAsync(Stream stream)
    {
        var buffer = new byte[4];
        await ReadExactAsync(stream, buffer);
        return BinaryPrimitives.ReadUInt32LittleEndian(buffer);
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

    private static async Task ReplyAsync(Stream stream, uint status, byte[] data)
    {
        var header = new byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(header, status);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(4), (uint)data.Length);

        await stream.WriteAsync(header);
        if (data.Length > 0)
            await stream.WriteAsync(data);

        await stream.FlushAsync();
    }
}
