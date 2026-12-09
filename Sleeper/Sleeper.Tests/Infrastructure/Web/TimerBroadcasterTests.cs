using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Infrastructure.Web.Contracts;
using Sleeper.Infrastructure.Web.WebSockets;
using System.Net.WebSockets;
using System.Text.Json;
using Xunit;

namespace Sleeper.Tests.Infrastructure.Web;

public class TimerBroadcasterTests
{
    [Fact]
    public async Task HandleAsync_SendsCurrentTimerStateWhenClientConnects()
    {
        var broadcaster = new TimerBroadcaster(new FakeTaskSchedulerService(TimeSpan.FromSeconds(125)));
        var socket = new ClosingWebSocket();

        await broadcaster.HandleAsync(socket, TestContext.Current.CancellationToken);

        var message = JsonSerializer.Deserialize<TimerStateMessage>(
            socket.SentMessage!,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(message);
        Assert.Equal("remaining", message.Type);
        Assert.Equal(125, message.Seconds);
        Assert.True(message.IsRunning);
        Assert.Equal(WebSocketState.Closed, socket.State);
    }

    private sealed class FakeTaskSchedulerService(TimeSpan remaining) : ITaskSchedulerService
    {
        public event Action<TimeSpan>? RemainingTimeChanged;
        public bool IsRunning => true;
        public void ScheduleTask(SystemAction action, long timeSettledInSeconds) => throw new NotSupportedException();
        public void Pause() => throw new NotSupportedException();
        public void Resume() => throw new NotSupportedException();
        public void Cancel() => throw new NotSupportedException();
        public void Adjust(long seconds) => throw new NotSupportedException();
        public TimeSpan GetRemainingTime() => remaining;
    }

    private sealed class ClosingWebSocket : WebSocket
    {
        private WebSocketState _state = WebSocketState.Open;
        private WebSocketCloseStatus? _closeStatus;
        private string? _closeStatusDescription;

        public byte[]? SentMessage { get; private set; }
        public override WebSocketCloseStatus? CloseStatus => _closeStatus;
        public override string? CloseStatusDescription => _closeStatusDescription;
        public override WebSocketState State => _state;
        public override string? SubProtocol => null;

        public override void Abort() => _state = WebSocketState.Aborted;

        public override Task CloseAsync(
            WebSocketCloseStatus closeStatus,
            string? statusDescription,
            CancellationToken cancellationToken)
        {
            _closeStatus = closeStatus;
            _closeStatusDescription = statusDescription;
            _state = WebSocketState.Closed;
            return Task.CompletedTask;
        }

        public override Task CloseOutputAsync(
            WebSocketCloseStatus closeStatus,
            string? statusDescription,
            CancellationToken cancellationToken) =>
            CloseAsync(closeStatus, statusDescription, cancellationToken);

        public override void Dispose() => _state = WebSocketState.Closed;

        public override Task<WebSocketReceiveResult> ReceiveAsync(
            ArraySegment<byte> buffer,
            CancellationToken cancellationToken)
        {
            _state = WebSocketState.CloseReceived;
            return Task.FromResult(new WebSocketReceiveResult(0, WebSocketMessageType.Close, true));
        }

        public override Task SendAsync(
            ArraySegment<byte> buffer,
            WebSocketMessageType messageType,
            bool endOfMessage,
            CancellationToken cancellationToken)
        {
            SentMessage = buffer.ToArray();
            return Task.CompletedTask;
        }
    }
}
