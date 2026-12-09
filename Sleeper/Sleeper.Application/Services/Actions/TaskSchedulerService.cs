using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Entities.Timers;
using System.Diagnostics;

namespace Sleeper.Application.Services.System
{
    public class TaskSchedulerService : ITaskSchedulerService
    {
        private readonly SleepTimer _timer = new();
        private readonly ISystemActionExecutor _executor;
        private SystemAction? _action;

        public event Action<TimeSpan>? RemainingTimeChanged;
        public bool IsRunning => _timer.IsRunning;

        public TaskSchedulerService(ISystemActionExecutor executor)
        {
            _executor = executor;
            _timer.Finished += () => _ = HandleFinishedAsync();
            _timer.RemainingTimeChanged += remaining => RemainingTimeChanged?.Invoke(remaining);
        }

        public void ScheduleTask(SystemAction action, long timeSettledInSeconds)
        {
            ArgumentNullException.ThrowIfNull(action);
            if (timeSettledInSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(timeSettledInSeconds), "Duration must be greater than zero.");

            _timer.Stop();
            _action = action;
            _timer.SetDuration(timeSettledInSeconds);
            _timer.Start();
            NotifyRemainingTimeChanged();
        }

        private async Task HandleFinishedAsync()
        {
            var action = _action;
            if (action is null) return;

            try
            {
                await _executor.ExecuteAsync(action);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[TaskSchedulerService] Error executing action: {ex}");
            }
        }

        public void Pause()
        {
            _timer.Pause();
            NotifyRemainingTimeChanged();
        }

        public void Resume()
        {
            _timer.Resume();
            NotifyRemainingTimeChanged();
        }

        public void Cancel()
        {
            _timer.Stop();
            NotifyRemainingTimeChanged();
        }

        public void Adjust(long seconds)
        {
            _timer.AdjustDurationBySeconds(seconds);
            NotifyRemainingTimeChanged();
        }

        public TimeSpan GetRemainingTime() => _timer.GetRemainingTime();

        private void NotifyRemainingTimeChanged() => RemainingTimeChanged?.Invoke(_timer.GetRemainingTime());
    }
}