using System.Net;
using System.Net.Sockets;
using OasisReborn.Core.Network;
using Xunit;

namespace OasisReborn.Core.Tests;

public class ProxyTests
{
    [Fact]
    public async Task Clientless_proxy_connects_to_the_gateway_and_raises_GatewayConnected()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        try
        {
            var port = (ushort)((IPEndPoint)listener.LocalEndpoint).Port;

            var manager = new PacketManager();
            using var proxy = new Proxy(manager) { Clientless = true };

            var connected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            proxy.GatewayConnected += () => connected.TrySetResult(true);

            proxy.Start(0, "127.0.0.1", port);

            using var accepted = await listener.AcceptTcpClientAsync();

            Assert.True(await connected.Task.WaitAsync(TimeSpan.FromSeconds(5)));
            Assert.True(proxy.IsConnectedToGatewayserver);
            Assert.False(proxy.IsConnectedToAgentserver);
        }
        finally
        {
            listener.Stop();
        }
    }
}
