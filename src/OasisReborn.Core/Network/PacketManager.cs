using System.IO;

namespace OasisReborn.Core.Network;

/// <summary>
///     Holds the packet handlers, hooks and pending callbacks of one session (one account / tab).
///     Replaces the static PacketManager of OasisBot: every session owns its own instance.
/// </summary>
public sealed class PacketManager
{
    private readonly List<IPacketHandler> _handlers = new();
    private readonly List<IPacketHook> _hooks = new();
    private readonly List<AwaitCallback> _callbacks = new();
    private readonly object _callbackLock = new();

    /// <summary>
    ///     Sends a locked packet to the given destination. Set by the session that owns this manager.
    /// </summary>
    public Action<Packet, PacketDestination>? Send { get; set; }

    /// <summary>
    ///     The session that owns this manager; the handlers receive it.
    /// </summary>
    public Sessions.BotSession? Session { get; internal set; }

    public IReadOnlyList<IPacketHandler> Handlers => _handlers;

    public IReadOnlyList<IPacketHook> Hooks => _hooks;

    public void RegisterHandler(IPacketHandler handler) => _handlers.Add(handler);

    public void RemoveHandler(IPacketHandler handler) => _handlers.Remove(handler);

    public void RegisterHook(IPacketHook hook) => _hooks.Add(hook);

    public void RemoveHook(IPacketHook hook) => _hooks.Remove(hook);

    /// <summary>
    ///     Calls every handler registered for the packet's opcode and destination.
    /// </summary>
    public void CallHandler(Packet packet, PacketDestination destination)
    {
        foreach (var handler in _handlers.Where(h => h != null && h.Opcode == packet.Opcode && h.Destination == destination).ToList())
        {
            handler.Invoke(Session!, packet);
            packet.SeekRead(0, SeekOrigin.Begin);
        }
    }

    /// <summary>
    ///     Calls the registered hooks and returns the replaced packet.
    /// </summary>
    public Packet CallHook(Packet packet, PacketDestination destination)
    {
        foreach (var hook in _hooks.Where(h => packet != null && h.Opcode == packet.Opcode && h.Destination == destination).ToList())
            packet = hook.ReplacePacket(Session!, packet);

        return packet;
    }

    /// <summary>
    ///     Calls the callbacks waiting for this opcode.
    /// </summary>
    public void CallCallback(Packet packet)
    {
        lock (_callbackLock)
        {
            var matching = _callbacks.Where(c => c.ResponseOpcode == packet.Opcode).ToList();

            foreach (var callback in matching)
            {
                packet.SeekRead(0, SeekOrigin.Begin);
                callback.Invoke(packet);
            }

            _callbacks.RemoveAll(c => c.IsClosed);
        }
    }

    /// <summary>
    ///     Sends the packet through the session's <see cref="Send" /> delegate.
    /// </summary>
    public void SendPacket(Packet packet, PacketDestination destination)
    {
        if (Send == null)
            return;

        if (!packet.Locked)
            packet.Lock();

        try
        {
            Send(packet, destination);
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
        }
    }

    /// <summary>
    ///     Sends the packet and registers the callbacks waiting for its response.
    /// </summary>
    public void SendPacket(Packet packet, PacketDestination destination, params AwaitCallback[] callbacks)
    {
        if (Send == null)
            return;

        lock (_callbackLock)
            _callbacks.AddRange(callbacks);

        SendPacket(packet, destination);
    }

    /// <summary>
    ///     Gets the handlers by opcode, or all handlers when no opcode is given.
    /// </summary>
    public List<IPacketHandler> GetHandlers(ushort? opcode = null)
    {
        return opcode == null ? _handlers.ToList() : _handlers.Where(h => h.Opcode == opcode).ToList();
    }

    /// <summary>
    ///     Gets the hooks by opcode, or all hooks when no opcode is given.
    /// </summary>
    public List<IPacketHook> GetHooks(ushort? opcode = null)
    {
        return opcode == null ? _hooks.ToList() : _hooks.Where(h => h.Opcode == opcode).ToList();
    }
}
