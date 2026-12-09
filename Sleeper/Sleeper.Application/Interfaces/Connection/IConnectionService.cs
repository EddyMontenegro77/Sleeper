using Sleeper.Application.Models.Connection;

namespace Sleeper.Application.Interfaces.Connection
{
    internal interface IConnectionService
    {
        bool IsValidToken(string? token);
        string? GetConnectionUrl();
    }
}
