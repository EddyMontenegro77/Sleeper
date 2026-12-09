using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using System.Diagnostics;

namespace Sleeper.Infrastructure.System.Execution;

public class LoggingSystemActionExecutor : ISystemActionExecutor
{
    public Task ExecuteAsync(SystemAction action, CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"[Sleeper] Would execute: {action.Kind} {action.Command}");
        return Task.CompletedTask;
    }
}