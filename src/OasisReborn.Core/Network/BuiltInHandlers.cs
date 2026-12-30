using System.Reflection;

namespace OasisReborn.Core.Network;

/// <summary>
///     Registers the packet handlers that ship with the core into a session's <see cref="PacketManager" />.
/// </summary>
public static class BuiltInHandlers
{
    /// <summary>
    ///     Creates one instance of every <see cref="IPacketHandler" /> in this assembly and registers it.
    /// </summary>
    /// <returns>The number of registered handlers.</returns>
    public static int Register(PacketManager manager)
    {
        var count = 0;

        foreach (var type in typeof(BuiltInHandlers).Assembly.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface || !typeof(IPacketHandler).IsAssignableFrom(type))
                continue;

            manager.RegisterHandler((IPacketHandler)Activator.CreateInstance(type, nonPublic: true)!);
            count++;
        }

        return count;
    }

    /// <summary>
    ///     Creates one instance of every <see cref="IPacketHook" /> in this assembly and registers it.
    /// </summary>
    /// <returns>The number of registered hooks.</returns>
    public static int RegisterHooks(PacketManager manager)
    {
        var count = 0;

        foreach (var type in typeof(BuiltInHandlers).Assembly.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface || !typeof(IPacketHook).IsAssignableFrom(type))
                continue;

            manager.RegisterHook((IPacketHook)Activator.CreateInstance(type, nonPublic: true)!);
            count++;
        }

        return count;
    }
}
