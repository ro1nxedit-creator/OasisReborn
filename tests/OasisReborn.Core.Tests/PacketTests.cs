using OasisReborn.Core.Network;
using Xunit;

namespace OasisReborn.Core.Tests;

public class PacketTests
{
    [Fact]
    public void Write_then_read_round_trips_scalars_and_strings()
    {
        var packet = new Packet(0x1234);
        packet.WriteInt(123456);
        packet.WriteUShort(7);
        packet.WriteString("Oasis");
        packet.WriteUnicode("سلام");
        packet.Lock();

        Assert.Equal(0x1234, packet.Opcode);
        Assert.Equal(123456, packet.ReadInt());
        Assert.Equal((ushort)7, packet.ReadUShort());
        Assert.Equal("Oasis", packet.ReadString());
        Assert.Equal("سلام", packet.ReadUnicode());
        Assert.Equal(0, packet.Remaining);
    }

    [Fact]
    public void Lock_then_unlock_keeps_the_written_bytes()
    {
        var packet = new Packet(0x0001);
        packet.WriteInt(42);
        var before = packet.GetBytes();

        packet.Lock();
        packet.Unlock();

        Assert.Equal(before, packet.GetBytes());
        Assert.False(packet.Locked);
    }

    [Fact]
    public void Reading_an_unlocked_packet_throws()
    {
        var packet = new Packet(0x0002);
        packet.WriteInt(1);

        Assert.Throws<System.Exception>(() => packet.ReadInt());
    }
}
