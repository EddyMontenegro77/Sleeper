namespace Sleeper.Application.Interfaces.Connection
{
    public interface IConnectionService
    {
        bool IsValidToken(string? token);
        string? GetConnectionUrl();
    }
}
