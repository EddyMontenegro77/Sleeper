
using Sleeper.Domain.Entities.Timers;
using Xunit;

namespace Sleeper.Tests.Domain.Entities.Timers
{
    public class SleepTimerClocklessTests
    {
        [Fact]
        public void Adjust_AddRemainingTime()
        {
            var timer = new SleepTimer(60);

            timer.AdjustDurationBySeconds(30);

            Assert.Equal(
                TimeSpan.FromSeconds(90),
                timer.GetRemainingTime());
        }

        [Fact]
        public void Adjust_WhenZeroOrLess_SetsMinimumToDefaultDuration()
        {
            var timer = new SleepTimer(5);

            timer.AdjustDurationBySeconds(-30);

            Assert.Equal(
                SleepTimer.DefaultDurationInSeconds,
                timer.GetRemainingTime());
        }

        [Fact]
        public void Constructor_SetsRemainingTimeToSettledDuration()
        {
            var timer = new SleepTimer(60);

            Assert.Equal(
                TimeSpan.FromSeconds(60),
                timer.GetRemainingTime());
        }

        [Fact]
        public void Adjust_NegativeValue_SubtractsFromRemainingTime()
        {
            var timer = new SleepTimer(60);

            timer.AdjustDurationBySeconds(-10);

            Assert.Equal(
                TimeSpan.FromSeconds(50),
                timer.GetRemainingTime());
        }

        [Fact]
        public void Adjust_ResultingExactlyZero_SetsDefaultDuration()
        {
            var timer = new SleepTimer(30);

            timer.AdjustDurationBySeconds(-30);

            Assert.Equal(
                SleepTimer.DefaultDurationInSeconds,
                timer.GetRemainingTime());
        }

        [Fact]
        public void Adjust_DoesNotChangeSettledDuration_SoResetGoesBack()
        {
            var timer = new SleepTimer(60);

            timer.AdjustDurationBySeconds(30);
            timer.Reset();

            Assert.Equal(
                TimeSpan.FromSeconds(60),
                timer.GetRemainingTime());
        }

        [Fact]
        public void SetDuration_ReplacesRemainingTime()
        {
            var timer = new SleepTimer(60);

            timer.SetDuration(20);

            Assert.Equal(
                TimeSpan.FromSeconds(20),
                timer.GetRemainingTime());
        }

        [Fact]
        public void SetDuration_Negative_ClampsToDefaultDuration()
        {
            var timer = new SleepTimer(60);

            timer.SetDuration(-5);

            Assert.Equal(
                SleepTimer.DefaultDurationInSeconds,
                timer.GetRemainingTime());
        }

        [Fact]
        public void PauseAndStop_WithoutStart_DoNotThrow()
        {
            var timer = new SleepTimer(10);

            var error = Record.Exception(() =>
            {
                timer.Pause();
                timer.Stop();
            });

            Assert.Null(error);
        }

        [Fact]
        public void AdjustDurationWhilePaused_ChangesRemainingTime()
        {
            var timer = new SleepTimer(60);

            timer.Start();
            timer.Pause();

            timer.AdjustDurationBySeconds(30);

            Assert.Equal(
                TimeSpan.FromSeconds(90),
                timer.GetRemainingTime());
        }

        [Fact]
        public void Reset_WhilePaused_RestoresSettledDuration()
        {
            var timer = new SleepTimer(60);

            timer.AdjustDurationBySeconds(30);

            timer.Start();
            timer.Pause();

            timer.Reset();

            Assert.Equal(
                TimeSpan.FromSeconds(60),
                timer.GetRemainingTime());
        }
    }
}
