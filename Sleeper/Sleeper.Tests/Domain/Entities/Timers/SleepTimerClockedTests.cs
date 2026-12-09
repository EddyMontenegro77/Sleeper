using Sleeper.Domain.Entities.Timers;
using Xunit;

namespace Sleeper.Tests.Domain.Entities.Timers
{
    public class SleepTimerClockedTests
    {
        [Fact]
        public async Task Finished_IsRaisedWhenTimerReachesZero()
        {
            var timer = new SleepTimer(2);
            var finished = new TaskCompletionSource();
            timer.Finished += () => finished.TrySetResult();

            timer.Start();

            var winner = await Task.WhenAny(
                finished.Task,
                Task.Delay(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken)
            );

            Assert.Same(finished.Task, winner);
        }

        [Fact]
        public async Task Pause_PreservesRemainingTime()
        {
            var timer = new SleepTimer(10);
            timer.Start();

            await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);

            timer.Pause();
            var remainingAtPause = timer.GetRemainingTime();

            await Task.Delay(TimeSpan.FromSeconds(1.5), TestContext.Current.CancellationToken);

            Assert.True(remainingAtPause < TimeSpan.FromSeconds(10));
            Assert.Equal(remainingAtPause, timer.GetRemainingTime());
        }

        [Fact]
        public async Task Stop_GoesBackToSettledDuration()
        {
            var timer = new SleepTimer(10);
            timer.Start();
            await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);

            timer.Stop();

            Assert.Equal(TimeSpan.FromSeconds(10), timer.GetRemainingTime());
        }

        private static async Task<bool> RaisedWithin(TaskCompletionSource tcs, TimeSpan timeout)
        {
            var winner = await Task.WhenAny(
                tcs.Task,
                Task.Delay(timeout, TestContext.Current.CancellationToken));
            return winner == tcs.Task;
        }

        [Fact]
        public async Task Start_DecreasesRemainingTimeOverTime()
        {
            var timer = new SleepTimer(10);
            timer.Start();

            await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);
            var remaining = timer.GetRemainingTime();
            timer.Stop();

            Assert.InRange(remaining.TotalSeconds, 7, 9);
        }

        [Fact]
        public async Task Start_CalledTwice_DoesNotDoubleTheSpeed()
        {
            var timer = new SleepTimer(10);
            timer.Start();
            timer.Start();

            await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);
            var remaining = timer.GetRemainingTime();
            timer.Stop();

            Assert.InRange(remaining.TotalSeconds, 7, 9);
        }

        [Fact]
        public async Task Resume_ContinuesFromWhereItPaused()
        {
            var timer = new SleepTimer(10);
            timer.Start();
            await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);
            timer.Pause();
            var atPause = timer.GetRemainingTime();

            timer.Resume();
            await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);
            var afterResume = timer.GetRemainingTime();
            timer.Stop();

            Assert.True(afterResume < atPause);
        }

        [Fact]
        public async Task Finished_IsRaisedOnlyOnce()
        {
            var timer = new SleepTimer(1);
            var count = 0;
            timer.Finished += () => Interlocked.Increment(ref count);

            timer.Start();
            await Task.Delay(TimeSpan.FromSeconds(3.5), TestContext.Current.CancellationToken);

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task Finished_ResetsTimerToSettledDuration()
        {
            var timer = new SleepTimer(2);
            var finished = new TaskCompletionSource();
            timer.Finished += () => finished.TrySetResult();

            timer.Start();
            await RaisedWithin(finished, TimeSpan.FromSeconds(5));

            Assert.Equal(TimeSpan.FromSeconds(2), timer.GetRemainingTime());
        }

        [Fact]
        public async Task Finished_IsNotRaisedAfterPause()
        {
            var timer = new SleepTimer(3);
            var raised = false;
            timer.Finished += () => raised = true;

            timer.Start();
            await Task.Delay(TimeSpan.FromSeconds(1.5), TestContext.Current.CancellationToken);
            timer.Pause();
            await Task.Delay(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);

            Assert.False(raised);
        }

        [Fact]
        public async Task Start_WithZeroDuration_FinishesOnFirstTick()
        {
            var timer = new SleepTimer(0);
            var finished = new TaskCompletionSource();
            timer.Finished += () => finished.TrySetResult();

            timer.Start();

            Assert.True(await RaisedWithin(finished, TimeSpan.FromSeconds(3)));
        }

        [Fact]
        public async Task Start_AfterFinished_CanRunAgain()
        {
            var timer = new SleepTimer(1);
            var count = 0;
            var second = new TaskCompletionSource();
            timer.Finished += () =>
            {
                if (Interlocked.Increment(ref count) == 2) second.TrySetResult();
            };

            timer.Start();
            await Task.Delay(TimeSpan.FromSeconds(1.5), TestContext.Current.CancellationToken);
            timer.Start();

            Assert.True(await RaisedWithin(second, TimeSpan.FromSeconds(4)));
        }
    }
}
