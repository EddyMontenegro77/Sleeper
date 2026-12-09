
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;
using Sleeper.Infrastructure.System.Execution;
using Xunit;

namespace Sleeper.Tests.Infrastructure.System.Execution;

public class LoggingSystemActionExecutorTests
{
    private readonly LoggingSystemActionExecutor _executor = new();

    [Theory]
    [InlineData(SystemActionKind.Shutdown)]
    [InlineData(SystemActionKind.Restart)]
    [InlineData(SystemActionKind.LogOff)]
    [InlineData(SystemActionKind.Hibernate)]
    [InlineData(SystemActionKind.Sleep)]
    public async Task ExecuteAsync_ShouldCompleteSuccessfully_ForSystemActions(
        SystemActionKind kind)
    {
        var action = new SystemAction(kind);

        var exception = await Record.ExceptionAsync(
            () => _executor.ExecuteAsync(
            action,
            TestContext.Current.CancellationToken));

        Assert.Null(exception);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCompleteSuccessfully_ForCustomAction()
    {
        var action = new SystemAction(
            SystemActionKind.Custom,
            "echo test");

        var exception = await Record.ExceptionAsync(
            () => _executor.ExecuteAsync(
            action,
            TestContext.Current.CancellationToken));

        Assert.Null(exception);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnCompletedTask()
    {
        var action = new SystemAction(SystemActionKind.Shutdown);

        var result = _executor.ExecuteAsync(
            action,
            TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.True(result.IsCompletedSuccessfully);
        await result;
    }
}
