using Sleeper.Application.Models.Connection;
using Sleeper.Application.Services.Connection;
using System.Text.RegularExpressions;
using Xunit;

namespace Sleeper.Tests.Application.Services.Connection;

public class ConnectionServiceTests
{
    private static ConnectionService Create(string? ip = "192.168.1.20", int port = 8000) =>
        new(new FakeNetworkInfo(ip), new ConnectionOptions(port));

    private static string TokenFrom(string url) => url[(url.IndexOf("?t=") + 3)..];

    [Fact]
    public void GetConnectionUrl_BuildsUrlWithIpPortAndToken()
    {
        var url = Create().GetConnectionUrl();

        Assert.NotNull(url);
        Assert.Matches(new Regex(@"^http://192\.168\.1\.20:8000/\?t=[0-9A-F]{32}$"), url);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GetConnectionUrl_WithoutNetwork_ReturnsNull(string? ip)
    {
        Assert.Null(Create(ip).GetConnectionUrl());
    }

    [Fact]
    public void GetConnectionUrl_ReturnsTheSameTokenEachTime()
    {
        var service = Create();

        Assert.Equal(service.GetConnectionUrl(), service.GetConnectionUrl());
    }

    [Fact]
    public void GetConnectionUrl_ReflectsIpChanges()
    {
        var network = new FakeNetworkInfo("192.168.1.20");
        var service = new ConnectionService(network, new ConnectionOptions(8000));

        network.Ip = "10.0.0.5";

        Assert.StartsWith("http://10.0.0.5:8000/", service.GetConnectionUrl());
    }

    [Fact]
    public void IsValidToken_AcceptsTheTokenFromTheUrl()
    {
        var service = Create();
        var token = TokenFrom(service.GetConnectionUrl()!);

        Assert.True(service.IsValidToken(token));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("00000000000000000000000000000000")]
    public void IsValidToken_RejectsWrongOrMissingTokens(string? token)
    {
        Assert.False(Create().IsValidToken(token));
    }

    [Fact]
    public void EachInstance_HasItsOwnToken()
    {
        var a = Create();
        var b = Create();

        Assert.NotEqual(TokenFrom(a.GetConnectionUrl()!), TokenFrom(b.GetConnectionUrl()!));
        Assert.False(b.IsValidToken(TokenFrom(a.GetConnectionUrl()!)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(70000)]
    public void Constructor_InvalidPort_Throws(int port)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(port: port));
    }

    [Fact]
    public void Constructor_NullNetwork_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ConnectionService(null!, new ConnectionOptions(8000)));
    }

    [Fact]
    public void Constructor_NullOptions_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ConnectionService(new FakeNetworkInfo("192.168.1.20"), null!));
    }
}
