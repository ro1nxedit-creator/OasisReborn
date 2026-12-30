using OasisReborn.Core.Network;
using OasisReborn.Core.Sessions;
using Xunit;

namespace OasisReborn.Core.Tests;

public class PacketManagerTests
{
    private sealed class ReadIntHandler : IPacketHandler
    {
        public ushort Opcode => 0x1000;
        public PacketDestination Destination => PacketDestination.Server;
        public int Calls { get; private set; }
        public int Value { get; private set; }
        public BotSession LastSession { get; private set; }

        public void Invoke(BotSession session, Packet packet)
        {
            Calls++;
            LastSession = session;
            Value = packet.ReadInt();
        }
    }

    private sealed class ReplaceHook : IPacketHook
    {
        public ushort Opcode => 0x2000;
        public PacketDestination Destination => PacketDestination.Client;

        public Packet ReplacePacket(BotSession session, Packet packet) => new Packet(0x2001);
    }

    [Fact]
    public void CallHandler_invokes_the_matching_handler_and_rewinds_the_reader()
    {
        var manager = new PacketManager();
        var handler = new ReadIntHandler();
        manager.RegisterHandler(handler);

        var packet = new Packet(0x1000);
        packet.WriteInt(77);
        packet.Lock();

        manager.CallHandler(packet, PacketDestination.Server);

        Assert.Equal(1, handler.Calls);
        Assert.Equal(77, handler.Value);
        Assert.Equal(packet.Length, packet.ReaderPosition);
    }

    [Fact]
    public void CallHandler_skips_handlers_registered_for_another_destination()
    {
        var manager = new PacketManager();
        var handler = new ReadIntHandler();
        manager.RegisterHandler(handler);

        var packet = new Packet(0x1000);
        packet.WriteInt(1);
        packet.Lock();

        manager.CallHandler(packet, PacketDestination.Client);

        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public void CallHook_returns_the_replaced_packet()
    {
        var manager = new PacketManager();
        manager.RegisterHook(new ReplaceHook());

        var result = manager.CallHook(new Packet(0x2000), PacketDestination.Client);

        Assert.Equal(0x2001, result.Opcode);
    }

    [Fact]
    public void SendPacket_locks_the_packet_and_uses_the_send_delegate()
    {
        var manager = new PacketManager();
        Packet? sent = null;
        PacketDestination? destination = null;
        manager.Send = (packet, dest) =>
        {
            sent = packet;
            destination = dest;
        };

        var packet = new Packet(0x3000);
        packet.WriteInt(5);
        manager.SendPacket(packet, PacketDestination.Server);

        Assert.NotNull(sent);
        Assert.True(sent!.Locked);
        Assert.Equal(PacketDestination.Server, destination);
    }

    [Fact]
    public void CallCallback_invokes_the_waiter_for_its_opcode_and_closes_it()
    {
        var manager = new PacketManager();
        manager.Send = (_, _) => { };

        var value = 0;
        var callback = new AwaitCallback(
            packet =>
            {
                value = packet.ReadInt();
                return AwaitCallbackResult.Success;
            },
            0x4000
        );

        manager.SendPacket(new Packet(0x3FFF), PacketDestination.Server, callback);

        var response = new Packet(0x4000);
        response.WriteInt(9);
        response.Lock();

        manager.CallCallback(response);

        Assert.Equal(9, value);
        Assert.True(callback.IsCompleted);
        Assert.True(callback.IsClosed);
    }

    [Fact]
    public void CallHandler_passes_the_session_that_owns_the_manager()
    {
        var session = new BotSession { Name = "HandlerSession" };
        var handler = new ReadIntHandler();
        session.Packets.RegisterHandler(handler);

        var packet = new Packet(0x1000);
        packet.WriteInt(5);
        packet.Lock();

        session.Packets.CallHandler(packet, PacketDestination.Server);

        Assert.Same(session, handler.LastSession);
    }
}
