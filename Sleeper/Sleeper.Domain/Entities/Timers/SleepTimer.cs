using System.Diagnostics;

namespace Sleeper.Domain.Entities.Timers
{
    public class SleepTimer
    {
        private static readonly TimeSpan Step = TimeSpan.FromSeconds(1);
        private TimeSpan _timeSettled;
        private TimeSpan _remainingTime;
        private CancellationTokenSource? _cts;
        public static readonly TimeSpan DefaultDurationInSeconds = TimeSpan.FromSeconds(10);
        public const int DefaultDurationInSecondsValue = 10;
        private readonly Lock _gate = new();

        public event Action? Finished;
        public event Action<TimeSpan>? RemainingTimeChanged;

        public bool IsRunning
        {
            get { lock (_gate) { return _cts is not null; } }
        }

        public SleepTimer(long timeSettled = DefaultDurationInSecondsValue)
        {
            _timeSettled = TimeSpan.FromSeconds(timeSettled);
            _remainingTime = _timeSettled;
        }

        public void Start()
        {
            CancellationToken ct;
            lock (_gate)
            {
                if (_cts is not null) return;
                _cts = new CancellationTokenSource();
                ct = _cts.Token;
            }
            _ = RunAsync(ct);
        }

        private async Task RunAsync(CancellationToken ct)
        {
            using var timer = new PeriodicTimer(Step);
            try
            {
                while (await timer.WaitForNextTickAsync(ct))
                {
                    bool finished;

                    lock (_gate)
                    {
                        if (ct.IsCancellationRequested) break;
                        UpdateRemainingTime();
                        finished = _remainingTime <= TimeSpan.Zero;
                        if (finished) Stop();
                    }

                    if (finished)
                    {
                        RaiseFinished();
                        break;
                    }
                }
            }
            catch (OperationCanceledException) {}
        }

        private void RaiseFinished()
        {
            try { Finished?.Invoke(); }
            catch (Exception ex) { Debug.WriteLine($"[SleepTimer] Error while raising Finished: {ex}"); }
        }

        public void Stop()
        {
            lock (_gate)
            {
                Pause();
                Reset();
            }
        }

        public void Pause()
        {
            lock (_gate)
            {
                if (_cts is null) return;
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }

        public void Resume() => Start();

        public void Reset()
        {
            lock (_gate) { _remainingTime = _timeSettled; }
        }

        public void SetDuration(long timeSettled)
        {
            lock (_gate)
            {
                var newDuration = timeSettled < 0 ? DefaultDurationInSeconds : TimeSpan.FromSeconds(timeSettled);
                _timeSettled = newDuration;
                _remainingTime = _timeSettled;
            }
        }

        public void AdjustDurationBySeconds(long seconds)
        {
            var delta = TimeSpan.FromSeconds(seconds);
            lock (_gate)
            {
                var newRemaining = _remainingTime + delta;
                _remainingTime = newRemaining <= TimeSpan.Zero ? DefaultDurationInSeconds : newRemaining;
            }
        }

        private void UpdateRemainingTime()
        {
            if (_remainingTime > TimeSpan.Zero)
                _remainingTime -= Step;

            RemainingTimeChanged?.Invoke(_remainingTime);
        }

        public TimeSpan GetRemainingTime()
        {
            lock (_gate) { return _remainingTime; }
        }

        public TimeSpan GetTimeSettled()
        {
            lock (_gate) { return _timeSettled; }
        }
    }
}
