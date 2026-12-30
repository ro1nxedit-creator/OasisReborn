using System.Net;
using System.Net.Sockets;

namespace OasisReborn.Core.Extensions;

public static class SocketExtensions
{
    /// <summary>
    ///     Connects the socket with a timeout in milliseconds.
    /// </summary>
    public static void Connect(this Socket socket, string host, int port, int timeout)
    {
        var result = socket.BeginConnect(host, port, null, null);
        if (result.AsyncWaitHandle.WaitOne(timeout, true))
            socket.EndConnect(result);
        else
            throw new SocketException(10060); // Connection timed out.
    }

    /// <summary>
    ///     Resolves a host name to an <see cref="IPAddress" />, preferring IPv4 unless told otherwise.
    /// </summary>
    public static IPAddress? ToIPAddress(this string hostNameOrAddress, bool favorIpV6 = false)
    {
        var favoredFamily = favorIpV6 ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork;
        var addrs = Dns.GetHostAddresses(hostNameOrAddress);
        return addrs.FirstOrDefault(addr => addr.AddressFamily == favoredFamily) ?? addrs.FirstOrDefault();
    }
}
