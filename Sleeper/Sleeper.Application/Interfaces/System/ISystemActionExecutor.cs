using Sleeper.Domain.Entities.System;

namespace Sleeper.Application.Interfaces.System
{
    public interface ISystemActionExecutor
    {
        Task ExecuteAsync(
            SystemAction action,
            CancellationToken cancellationToken = default
            );
    }
}
