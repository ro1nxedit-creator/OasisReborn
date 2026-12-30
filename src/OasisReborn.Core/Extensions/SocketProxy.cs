#nullable disable warnings
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace OasisReborn.Core.Extensions;

public class SocketProxyException : Exception
{
    public SocketProxyException(string message)
        : base(message) { }
}

public static class SocketProxyExtensions
{
public static async Task<bool> ConnectViaProxy(this Socket socket, ProxyConfig config, bool logConnection = true)
    {
        if (logConnection)
        {
            Log.Notify(
                $"Trying to connect to proxy server [{config.ProxyIp}:{config.ProxyPort} / Version: {config.Version}]..."
            );
        }

        await socket.ConnectAsync(config.ProxyIp, config.ProxyPort);
        if (!socket.Connected)
            return false;

        if (logConnection)
            Log.Notify("Successfully connected to proxy server...");

        var portBuffer = new byte[2] { Convert.ToByte(config.Port / 256), Convert.ToByte(config.Port % 256) };

        var addressType = GetAddressType(config.Ip);
        var addressBytes = GetHostAddressBytes(addressType, config.Ip);

        if (config.Version == 5)
        {
            await socket.SendAsync(
                new byte[3]
                {
                    5,
                    1,
                    (byte)(string.IsNullOrEmpty(config.UserName) && string.IsNullOrEmpty(config.Password) ? 0 : 2),
                },
                SocketFlags.None
            );

            var response = new byte[2];
            await socket.ReceiveAsync(response, SocketFlags.None);
            var acceptedAuthMethod = response[1];
            if (acceptedAuthMethod == 0xff)
            {
                socket.Close();
                throw new SocketProxyException(
                    "The proxy destination does not accept the supported proxy client authentication methods."
                );
            }

            if (acceptedAuthMethod == 0x02 && string.IsNullOrWhiteSpace(config.UserName))
            {
                socket.Close();
                throw new SocketProxyException(
                    "The proxy destination requires a username and password for authentication."
                );
            }

            if (acceptedAuthMethod == 2)
            {
                var authBuffer = new byte[config.UserName.Length + config.Password.Length + 3];
                authBuffer[0] = 1;
                authBuffer[1] = (byte)config.UserName.Length;
                Array.Copy(Encoding.ASCII.GetBytes(config.UserName), 0, authBuffer, 2, config.UserName.Length);
                authBuffer[2 + config.UserName.Length] = (byte)config.Password.Length;

                Array.Copy(
                    Encoding.ASCII.GetBytes(config.Password),
                    0,
                    authBuffer,
                    config.UserName.Length + 3,
                    config.Password.Length
                );

                await socket.SendAsync(authBuffer, SocketFlags.None);

                response = new byte[2];

                await socket.ReceiveAsync(response, SocketFlags.None);

                if (response[1] != 0)
                {
                    socket.Close();
                    throw new SocketProxyException("Proxy authentication failed.");
                }
            }

            // +----+-----+-------+------+----------+----------+
            // |VER | CMD |  RSV  | ATYP | DST.ADDR | DST.PORT |
            // +----+-----+-------+------+----------+----------+
            // | 1  |  1  | X'00' |  1   | Variable |    2     |
            // +----+-----+-------+------+----------+----------+

            var buffer = new byte[4 + addressBytes.Length + 2];
            buffer[0] = 5;
            buffer[1] = 1;
            buffer[2] = 0;
            buffer[3] = addressType;
            addressBytes.CopyTo(buffer, 4);
            portBuffer.CopyTo(buffer, 4 + addressBytes.Length);
            await socket.SendAsync(buffer, SocketFlags.None);

            response = new byte[10];
            await socket.ReceiveAsync(response, SocketFlags.None);

            if (response[1] != 0)
            {
                HandleProxyCommandError(response, config.Ip, config.Port);
                return false;
            }

            return true;
        }

        // +----+----+----+----+----+----+----+----+----+----+....+----+
        // | VN | CD | DSTPORT |      DSTIP        | USERID       |NULL|
        // +----+----+----+----+----+----+----+----+----+----+....+----+
        //    1    1      2              4           variable       1

        if (addressType == 3)
        {
            addressBytes = Dns.GetHostAddresses(config.Ip)
                .First(address => address.AddressFamily == AddressFamily.InterNetwork)
                .GetAddressBytes();
        }

        var userIdBytes = Encoding.ASCII.GetBytes(config.UserName);

        var request = new byte[9 + userIdBytes.Length];
        request[0] = 4;
        request[1] = 1;
        portBuffer.CopyTo(request, 2);
        addressBytes.CopyTo(request, 4);
        userIdBytes.CopyTo(request, 8);
        request[8 + userIdBytes.Length] = 0x00;

        await socket.SendAsync(request, SocketFlags.None);

        var responseBuffer = new byte[8];
        await socket.ReceiveAsync(responseBuffer, SocketFlags.None);
        return responseBuffer[1] == 0x5A;
    }

    private static void HandleProxyCommandError(byte[] response, string destinationHost, int destinationPort)
    {
        var replyCode = response[1];
        var proxyErrorText = replyCode switch
        {
            1 => "a general socks destination failure occurred",
            2 => "the connection is not allowed by proxy destination rule set",
            3 => "the network was unreachable",
            4 => "the host was unreachable",
            5 => "the connection was refused by the remote network",
            6 => "the time to live (TTL) has expired",
            7 => "the command issued by the proxy client is not supported by the proxy destination",
            8 => "the address type specified is not supported",
            _ => string.Format(
                CultureInfo.InvariantCulture,
                "an unknown SOCKS reply with the code value '{0}' was received",
                replyCode.ToString(CultureInfo.InvariantCulture)
            ),
        };
        var exceptionMsg = string.Format(
            CultureInfo.InvariantCulture,
            "proxy error: {0} for destination host {1} port number {2}.",
            proxyErrorText,
            destinationHost,
            destinationPort
        );

        throw new SocketProxyException(exceptionMsg);
    }

    private static byte GetAddressType(string host)
    {
        if (!IPAddress.TryParse(host, out var ipAddr))
            return 3;

        return ipAddr.AddressFamily switch
        {
            AddressFamily.InterNetwork => 1,
            AddressFamily.InterNetworkV6 => 4,
            _ => throw new SocketProxyException(
                string.Format(
                    "The host addess {0} of type '{1}' is not a supported address type.\n"
                        + "The supported types are InterNetwork and InterNetworkV6.",
                    host,
                    Enum.GetName(typeof(AddressFamily), ipAddr.AddressFamily)
                )
            ),
        };
    }

    private static byte[] GetHostAddressBytes(byte addressType, string host)
    {
        switch (addressType)
        {
            case 1:
            case 4:
                var hostAddress = Dns.GetHostAddresses(host);
                return hostAddress.First().GetAddressBytes();
            case 3:
                var bytes = new byte[host.Length + 1];
                bytes[0] = Convert.ToByte(host.Length);
                Encoding.ASCII.GetBytes(host).CopyTo(bytes, 1);
                return bytes;
            default:
                return null;
        }
    }
}
