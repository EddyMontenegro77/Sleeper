using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Infrastructure.Web.Endpoints;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using Xunit;

namespace Sleeper.Tests.Infrastructure.Web;

public class TimerEndpointsTests
{
    [Fact]
    public async Task Endpoints_ServeEnglishPageAndHandleTimerCommands()
    {
        var scheduler = new FakeTaskSchedulerService();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Services.AddSingleton<ITaskSchedulerService>(scheduler);
        await using var app = builder.Build();
        app.MapTimerEndpoints();
        await app.StartAsync(TestContext.Current.CancellationToken);

        try
        {
            var server = app.Services.GetRequiredService<Microsoft.AspNetCore.Hosting.Server.IServer>();
            var address = server.Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            using var client = new HttpClient { BaseAddress = new Uri(address) };
            var cancellationToken = TestContext.Current.CancellationToken;

            var page = await client.GetStringAsync("/", cancellationToken);
            Assert.Contains("<html lang=\"en\">", page);
            Assert.Contains("<img src=\"/sleeper-icon.svg\"", page);
            Assert.Contains(".page-header img { width: clamp(40px, 14vw, 56px);", page);
            Assert.Contains("id=\"target-date-time\" type=\"datetime-local\"", page);
            Assert.Contains("Math.ceil(remainingSeconds)", page);

            using var iconResponse = await client.GetAsync("/sleeper-icon.svg", cancellationToken);
            Assert.Equal(HttpStatusCode.OK, iconResponse.StatusCode);
            Assert.Equal("image/svg+xml", iconResponse.Content.Headers.ContentType?.MediaType);
            var icon = await iconResponse.Content.ReadAsStringAsync(cancellationToken);
            Assert.Contains("viewBox=\"0 0 24 24\"", icon);
            Assert.Contains("#76A9FA", icon);
            Assert.Contains("background: #111418", page);
            Assert.Contains("background: #4CAF50", page);
            Assert.Contains("text-align: center", page);
            Assert.Contains("Pause", page);
            Assert.Contains("WebSocket", page);
            Assert.Contains("HH:MM:SS", page);
            Assert.Contains("font-weight: 600", page);
            Assert.Contains("id=\"duration-hours\"", page);
            Assert.Contains("id=\"duration-minutes\"", page);
            Assert.Contains("id=\"duration-seconds\"", page);
            Assert.Contains("data-minutes=\"5\"", page);
            Assert.Contains("data-minutes=\"60\"", page);
            Assert.Contains("data-adjust-seconds=\"-600\"", page);
            Assert.Contains("data-adjust-seconds=\"600\"", page);
            Assert.Contains("#EF5350", page);
            Assert.Contains("#FFA726", page);
            Assert.Contains("#FF7043", page);
            Assert.Contains("#9CCC65", page);
            Assert.Contains("#66BB6A", page);
            Assert.Contains("#43A047", page);

            var scheduleResponse = await client.PostAsJsonAsync(
                "/timer/schedule",
                new { Action = "Sleep", Seconds = 120 },
                cancellationToken);
            Assert.Equal(HttpStatusCode.NoContent, scheduleResponse.StatusCode);
            Assert.Equal("Sleep", scheduler.ScheduledAction?.Kind.ToString());
            Assert.Equal(120, scheduler.ScheduledSeconds);
            Assert.True(scheduler.IsRunning);
            var timerState = await client.GetFromJsonAsync<Sleeper.Infrastructure.Web.Contracts.TimerStateMessage>("/timer/", cancellationToken);
            Assert.NotNull(timerState);
            Assert.True(timerState.IsRunning);

            var invalidActionResponse = await client.PostAsJsonAsync(
                "/timer/schedule",
                new { Action = "UnsupportedAction", Seconds = 120 },
                cancellationToken);
            Assert.Equal(HttpStatusCode.BadRequest, invalidActionResponse.StatusCode);

            var invalidDurationResponse = await client.PostAsJsonAsync(
                "/timer/schedule",
                new { Action = "Sleep", Seconds = 0 },
                cancellationToken);
            Assert.Equal(HttpStatusCode.BadRequest, invalidDurationResponse.StatusCode);

            Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/timer/pause", null, cancellationToken)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/timer/resume", null, cancellationToken)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/timer/cancel", null, cancellationToken)).StatusCode);

            var adjustResponse = await client.PostAsJsonAsync("/timer/adjust", new { Seconds = -30 }, cancellationToken);
            Assert.Equal(HttpStatusCode.NoContent, adjustResponse.StatusCode);
            Assert.Equal(-30, scheduler.LastAdjustment);
            Assert.Equal(1, scheduler.PauseCalls);
            Assert.Equal(1, scheduler.ResumeCalls);
            Assert.Equal(1, scheduler.CancelCalls);
        }
        finally
        {
            await app.StopAsync(TestContext.Current.CancellationToken);
        }
    }

    private sealed class FakeTaskSchedulerService : ITaskSchedulerService
    {
        public event Action<TimeSpan>? RemainingTimeChanged;
        public bool IsRunning { get; private set; }
        public SystemAction? ScheduledAction { get; private set; }
        public long ScheduledSeconds { get; private set; }
        public long LastAdjustment { get; private set; }
        public int PauseCalls { get; private set; }
        public int ResumeCalls { get; private set; }
        public int CancelCalls { get; private set; }

        public void ScheduleTask(SystemAction action, long timeSettledInSeconds)
        {
            ScheduledAction = action;
            ScheduledSeconds = timeSettledInSeconds;
            IsRunning = true;
            RemainingTimeChanged?.Invoke(TimeSpan.FromSeconds(timeSettledInSeconds));
        }

        public void Pause() { PauseCalls++; IsRunning = false; }
        public void Resume() { ResumeCalls++; IsRunning = true; }
        public void Cancel() { CancelCalls++; IsRunning = false; }
        public void Adjust(long seconds) => LastAdjustment = seconds;
        public TimeSpan GetRemainingTime() => TimeSpan.FromSeconds(ScheduledSeconds);
    }
}
