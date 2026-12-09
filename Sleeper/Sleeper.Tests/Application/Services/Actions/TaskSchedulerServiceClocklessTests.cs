using Sleeper.Application.Services.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;
using Xunit;

namespace Sleeper.Tests.Application.Services.System
{
    public class TaskSchedulerServiceClocklessTests
    {
        private static readonly SystemAction Sleep = new(SystemActionKind.Sleep);

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void ScheduleTask_ZeroOrNegativeSeconds_Throws(long seconds)
        {
            var service = new TaskSchedulerService(new FakeSystemActionExecutor());

            Assert.Throws<ArgumentOutOfRangeException>(() => service.ScheduleTask(Sleep, seconds));
        }

        [Fact]
        public void ScheduleTask_NullAction_Throws()
        {
            var service = new TaskSchedulerService(new FakeSystemActionExecutor());

            Assert.Throws<ArgumentNullException>(() => service.ScheduleTask(null!, 10));
        }

        [Fact]
        public void ScheduleTask_SetsRemainingTime()
        {
            var service = new TaskSchedulerService(new FakeSystemActionExecutor());

            service.ScheduleTask(Sleep, 60);
            var remaining = service.GetRemainingTime();
            service.Cancel();

            Assert.InRange(remaining.TotalSeconds, 59, 60);
        }

        [Fact]
        public void Adjust_ChangesRemainingTime()
        {
            var service = new TaskSchedulerService(new FakeSystemActionExecutor());

            service.ScheduleTask(Sleep, 60);
            service.Adjust(30);
            var remaining = service.GetRemainingTime();
            service.Cancel();

            Assert.InRange(remaining.TotalSeconds, 89, 90);
        }
    }
}
