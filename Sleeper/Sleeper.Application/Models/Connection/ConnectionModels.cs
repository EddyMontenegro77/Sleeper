namespace Sleeper.Application.Models.Connection
{
    public sealed record ConnectionInfo(string Url, byte[] QrPng);

    public sealed record ConnectionOptions(int Port);
}
