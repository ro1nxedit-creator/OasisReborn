#nullable disable warnings
using System.Buffers.Binary;
using System.IO.Pipes;

namespace OasisReborn.Core.Agent;

/// <summary>
///     The bot side of the agent's named pipe (see agent/src/pipe.cpp):
///     <c>\\.\pipe\OasisReborn.Agent.&lt;pid&gt;</c>.
/// </summary>
public sealed class AgentClient : IDisposable
{
    public const uint CommandPing = 1;
    public const uint CommandReadMemory = 2;
    public const uint CommandWriteMemory = 3;

    public const uint StatusOk = 0;

    private readonly NamedPipeClientStream _pipe;
    private readonly object _gate = new();

    public AgentClient(int processId, int timeoutMs = 3000)
    {
        _pipe = new NamedPipeClientStream(".", GetPipeName(processId), PipeDirection.InOut, PipeOptions.None);
        _pipe.Connect(timeoutMs);
    }

    public static string GetPipeName(int processId) => $"OasisReborn.Agent.{processId}";

    public bool Ping()
    {
        lock (_gate)
        {
            WriteCommand(CommandPing);

            var (status, data) = ReadReply();

            return status == StatusOk && data.Length == 4;
        }
    }

    public byte[] ReadMemory(ulong address, int size)
    {
        lock (_gate)
        {
            Span<byte> arguments = stackalloc byte[12];
            BinaryPrimitives.WriteUInt64LittleEndian(arguments, address);
            BinaryPrimitives.WriteUInt32LittleEndian(arguments[8..], (uint)size);

            WriteCommand(CommandReadMemory, arguments);

            var (status, data) = ReadReply();
            if (status != StatusOk)
                throw new InvalidOperationException(
                    $"The agent refused to read {size} bytes at 0x{address:X} (status {status})."
                );

            return data;
        }
    }

    public void WriteMemory(ulong address, byte[] data)
    {
        lock (_gate)
        {
            var arguments = new byte[12 + data.Length];
            BinaryPrimitives.WriteUInt64LittleEndian(arguments, address);
            BinaryPrimitives.WriteUInt32LittleEndian(arguments.AsSpan(8), (uint)data.Length);
            data.CopyTo(arguments, 12);

            WriteCommand(CommandWriteMemory, arguments);

            var (status, _) = ReadReply();
            if (status != StatusOk)
                throw new InvalidOperationException(
                    $"The agent refused to write {data.Length} bytes at 0x{address:X} (status {status})."
                );
        }
    }

    public void Dispose() => _pipe.Dispose();

    private void WriteCommand(uint command, ReadOnlySpan<byte> arguments = default)
    {
        Span<byte> header = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(header, command);

        _pipe.Write(header);
        if (!arguments.IsEmpty)
            _pipe.Write(arguments);

        _pipe.Flush();
    }

    private (uint Status, byte[] Data) ReadReply()
    {
        Span<byte> header = stackalloc byte[8];
        ReadExactly(header);

        var status = BinaryPrimitives.ReadUInt32LittleEndian(header);
        var size = BinaryPrimitives.ReadUInt32LittleEndian(header[4..]);

        var data = new byte[size];
        if (size > 0)
            ReadExactly(data);

        return (status, data);
    }

    private void ReadExactly(Span<byte> buffer)
    {
        var read = 0;
        while (read < buffer.Length)
        {
            var count = _pipe.Read(buffer[read..]);
            if (count == 0)
                throw new EndOfStreamException("The agent closed the pipe.");

            read += count;
        }
    }
}
