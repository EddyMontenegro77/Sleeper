using Sleeper.Application.Interfaces.Connection;
using Sleeper.Application.Interfaces.Network;
using Sleeper.Application.Models.Connection;
using System.Security.Cryptography;
using System.Text;

namespace Sleeper.Application.Services.Connection;

public class ConnectionService : IConnectionService
{
    private readonly INetworkInfo _network;
    private readonly ConnectionOptions _options;
    private readonly string _token = GenerateToken();

    public ConnectionService(INetworkInfo network, ConnectionOptions options)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(options);
        if (options.Port is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(options), "Port must be between 1 and 65535.");

        _network = network;
        _options = options;
    }

    public string? GetConnectionUrl()
    {
        var ip = _network.GetLocalIpAddress();
        return string.IsNullOrWhiteSpace(ip)
            ? null
            : $"http://{ip}:{_options.Port}/?t={_token}";
    }

    public bool IsValidToken(string? token)
    {
        if (string.IsNullOrEmpty(token)) return false;

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(token),
            Encoding.UTF8.GetBytes(_token));
    }

    private static string GenerateToken() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
}