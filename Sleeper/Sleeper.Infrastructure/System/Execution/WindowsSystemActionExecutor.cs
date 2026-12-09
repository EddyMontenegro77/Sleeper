using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Sleeper.Infrastructure.System.Execution;

public partial class WindowsSystemActionExecutor : ISystemActionExecutor
{
    [LibraryImport("powrprof.dll", EntryPoint = "SetSuspendState", SetLastError = true)]
    private static partial byte SetSuspendState(byte hibernate, byte forceCritical, byte disableWakeEvent);

    public Task ExecuteAsync(SystemAction action, CancellationToken cancellationToken = default)
    {
        return action.Kind switch
        {
            SystemActionKind.Shutdown => RunAsync("shutdown", "/s /t 0", cancellationToken),
            SystemActionKind.Restart => RunAsync("shutdown", "/r /t 0", cancellationToken),
            SystemActionKind.LogOff => RunAsync("shutdown", "/l", cancellationToken),
            SystemActionKind.Hibernate => RunAsync("shutdown", "/h", cancellationToken),
            SystemActionKind.Sleep => SleepAsync(),
            SystemActionKind.Custom => RunAsync("cmd.exe", $"/c {action.Command}", cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action.Kind, "Unsupported action.")
        };
    }

    private static Task SleepAsync()
    {
        if (SetSuspendState(0, 0, 0) == 0)
            throw new InvalidOperationException("Could not put the system to sleep.");
        return Task.CompletedTask;
    }

    private static async Task RunAsync(string file, string args, CancellationToken ct)
    {
        using var process = Process.Start(new ProcessStartInfo(file, args)
        {
            CreateNoWindow = true,
            UseShellExecute = false
        }) ?? throw new InvalidOperationException($"Could not start '{file}'.");

        await process.WaitForExitAsync(ct);

        if (process.ExitCode != 0)
            throw new InvalidOperationException($"'{file} {args}' terminated with code {process.ExitCode}.");
    }
}