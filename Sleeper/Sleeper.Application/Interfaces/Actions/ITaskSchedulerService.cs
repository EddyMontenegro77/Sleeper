using Sleeper.Domain.Entities.System;

namespace Sleeper.Application.Interfaces.System
{
    public interface ITaskSchedulerService
    {
        event Action<TimeSpan>? RemainingTimeChanged;
        bool IsRunning { get; }

        public void ScheduleTask(SystemAction action, long timeSettledInSeconds);
        void Pause();
        void Resume();
        void Cancel();
        void Adjust(long seconds);
        TimeSpan GetRemainingTime();
    }
}
