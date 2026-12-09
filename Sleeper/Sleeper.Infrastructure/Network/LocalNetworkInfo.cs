using Sleeper.Application.Interfaces.Network;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Sleeper.Infrastructure.Network;

public class LocalNetworkInfo : INetworkInfo
{
    public string? GetLocalIpAddress()
    {
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(IsUsable)
            .Select(ni => ni.GetIPProperties())
            .Where(HasIPv4Gateway)
            .SelectMany(props => props.UnicastAddresses)
            .Select(unicast => unicast.Address)
            .FirstOrDefault(IsUsableIPv4)
            ?.ToString();
    }

    private static bool IsUsable(NetworkInterface ni) =>
        ni.OperationalStatus == OperationalStatus.Up &&
        ni.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel);

    private static bool HasIPv4Gateway(IPInterfaceProperties props) =>
        props.GatewayAddresses.Any(g =>
            g.Address.AddressFamily == AddressFamily.InterNetwork &&
            !g.Address.Equals(IPAddress.Any));

    private static bool IsUsableIPv4(IPAddress address)
    {
        if (address.AddressFamily != AddressFamily.InterNetwork) return false;
        var bytes = address.GetAddressBytes();
        return !(bytes[0] == 169 && bytes[1] == 254);
    }
}