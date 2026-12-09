using Sleeper.Application.Interfaces.Network;

namespace Sleeper.Tests.Application.Services.Connection;

internal sealed class FakeNetworkInfo(string? ip) : INetworkInfo
{
    public string? Ip { get; set; } = ip;
    public string? GetLocalIpAddress() => Ip;
}