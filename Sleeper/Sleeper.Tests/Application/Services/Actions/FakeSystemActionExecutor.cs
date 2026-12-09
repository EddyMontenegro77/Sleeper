using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;

namespace Sleeper.Tests.Application.Services;

internal sealed class FakeSystemActionExecutor : ISystemActionExecutor
{
    private int _callCount;

    public SystemAction? Last { get; private set; }
    public int CallCount => Volatile.Read(ref _callCount);
    public Exception? ExceptionToThrow { get; set; }

    public Task ExecuteAsync(SystemAction action, CancellationToken cancellationToken = default)
    {
        Last = action;
        Interlocked.Increment(ref _callCount);
        return ExceptionToThrow is null
            ? Task.CompletedTask
            : Task.FromException(ExceptionToThrow);
    }

    public async Task<bool> WaitForCallsAsync(int count, TimeSpan timeout, CancellationToken ct)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (CallCount < count)
        {
            if (DateTime.UtcNow >= deadline) return false;
            await Task.Delay(20, ct);
        }
        return true;
    }
}