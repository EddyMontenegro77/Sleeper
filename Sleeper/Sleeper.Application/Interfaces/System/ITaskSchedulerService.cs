using Sleeper.Domain.Entities.System;

namespace Sleeper.Application.Interfaces.System
{
    internal interface ITaskSchedulerService
    {
        event Action<TimeSpan>? RemainingTimeChanged;

        public void ScheduleTask(SystemAction action, long timeSettledInSeconds);
        void Pause();
        void Resume();
        void Cancel();
        void Adjust(long seconds);
        TimeSpan GetRemainingTime();
    }
}
