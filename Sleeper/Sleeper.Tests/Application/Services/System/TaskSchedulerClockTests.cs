using Sleeper.Application.Services.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;
using Xunit;

namespace Sleeper.Tests.Application.Services.System
{
    public class TaskSchedulerClockTests
    {
        private static readonly SystemAction Sleep = new(SystemActionKind.Sleep);
        private static readonly SystemAction Shutdown = new(SystemActionKind.Shutdown);
        private static readonly TimeSpan Wait = TimeSpan.FromSeconds(5);

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        [Fact]
        public async Task ScheduleTask_WhenTimerFinishes_ExecutesTheAction()
        {
            var executor = new FakeSystemActionExecutor();
            var service = new TaskSchedulerService(executor);

            service.ScheduleTask(Sleep, 1);

            Assert.True(await executor.WaitForCallsAsync(1, Wait, Ct));
            Assert.Equal(Sleep, executor.Last);
        }

        [Fact]
        public async Task Cancel_PreventsExecution()
        {
            var executor = new FakeSystemActionExecutor();
            var service = new TaskSchedulerService(executor);

            service.ScheduleTask(Sleep, 1);
            service.Cancel();

            Assert.False(await executor.WaitForCallsAsync(1, TimeSpan.FromSeconds(2.5), Ct));
        }

        [Fact]
        public async Task Cancel_ResetsRemainingTimeToScheduledDuration()
        {
            var service = new TaskSchedulerService(new FakeSystemActionExecutor());

            service.ScheduleTask(Sleep, 60);
            await Task.Delay(TimeSpan.FromSeconds(1.5), Ct);
            service.Cancel();

            Assert.Equal(TimeSpan.FromSeconds(60), service.GetRemainingTime());
        }

        [Fact]
        public async Task Pause_PreventsExecution_UntilResumed()
        {
            var executor = new FakeSystemActionExecutor();
            var service = new TaskSchedulerService(executor);

            service.ScheduleTask(Sleep, 2);
            service.Pause();

            Assert.False(await executor.WaitForCallsAsync(1, TimeSpan.FromSeconds(3), Ct));

            service.Resume();

            Assert.True(await executor.WaitForCallsAsync(1, Wait, Ct));
        }

        [Fact]
        public async Task ScheduleTask_Twice_OnlyTheLastActionRuns()
        {
            var executor = new FakeSystemActionExecutor();
            var service = new TaskSchedulerService(executor);

            service.ScheduleTask(Sleep, 3);
            service.ScheduleTask(Shutdown, 1);

            Assert.True(await executor.WaitForCallsAsync(1, Wait, Ct));
            await Task.Delay(TimeSpan.FromSeconds(2.5), Ct);

            Assert.Equal(1, executor.CallCount);
            Assert.Equal(Shutdown, executor.Last);
        }

        [Fact]
        public async Task WhenExecutorThrows_ServiceKeepsWorking()
        {
            var executor = new FakeSystemActionExecutor
            {
                ExceptionToThrow = new InvalidOperationException("boom")
            };
            var service = new TaskSchedulerService(executor);

            service.ScheduleTask(Sleep, 1);
            Assert.True(await executor.WaitForCallsAsync(1, Wait, Ct));
            await Task.Delay(200, Ct);

            executor.ExceptionToThrow = null;
            service.ScheduleTask(Sleep, 1);

            Assert.True(await executor.WaitForCallsAsync(2, Wait, Ct));
        }
    }
}
