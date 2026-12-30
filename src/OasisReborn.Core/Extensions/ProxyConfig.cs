#nullable disable warnings
using System.Net;

namespace OasisReborn.Core.Extensions;

/// <summary>
///     The SOCKS proxy settings the server connection uses (old RSBot.Core.Extensions.ProxyConfig).
/// </summary>
public struct ProxyConfig
{
    public string Ip;
    public int Port;
    public string ProxyIp;
    public int ProxyPort;
    public string UserName;
    public string Password;
    public byte Version;
    public int TimeOut;

    public static bool TryGetProxy(out ProxyConfig config) => TryGetProxy(null, 0, out config);

    public static bool TryGetProxy(string ip, int port, out ProxyConfig config)
    {
        config = new ProxyConfig
        {
            Ip = ip,
            Port = port,
            TimeOut = 5000,
        };

        var proxy = GlobalConfig.Profile.Bot.Proxy;
        if (proxy?.IsActive != true)
            return false;

        config.ProxyIp = proxy.Ip;
        config.ProxyPort = proxy.Port;
        config.Version = proxy.Version;
        config.UserName = string.IsNullOrWhiteSpace(proxy.Username) ? string.Empty : proxy.Username;
        config.Password = string.IsNullOrWhiteSpace(proxy.Password) ? string.Empty : proxy.Password;

        return true;
    }

    public readonly WebProxy CreateWebProxy()
    {
        var scheme = Version == 5 ? "socks5" : "socks4";
        var proxy = new WebProxy(new UriBuilder(scheme, ProxyIp, ProxyPort).Uri);

        if (!string.IsNullOrEmpty(UserName) || !string.IsNullOrEmpty(Password))
            proxy.Credentials = new NetworkCredential(UserName ?? string.Empty, Password ?? string.Empty);

        return proxy;
    }
}
