using Sleeper.Infrastructure.Network;
using System.Net;
using System.Net.Sockets;
using Xunit;

namespace Sleeper.Tests.Infrastructure.Network
{
    public class LocalNetworkInfoTests
    {
        [Fact]
        public void GetLocalIpAddress_ReturnsNullOrAValidIPv4()
        {
            var ip = new LocalNetworkInfo().GetLocalIpAddress();

            if (ip is null) return;

            Assert.True(IPAddress.TryParse(ip, out var parsed));
            Assert.Equal(AddressFamily.InterNetwork, parsed.AddressFamily);
        }
    }
}
