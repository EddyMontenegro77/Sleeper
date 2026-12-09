using Sleeper.Application.Interfaces.System;
using Sleeper.Infrastructure.Web.Contracts;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text.Json;

namespace Sleeper.Infrastructure.Web.WebSockets;

public sealed class TimerBroadcaster : IDisposable
{
    private sealed record Client(WebSocket Socket, SemaphoreSlim SendLock);

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly ConcurrentDictionary<Guid, Client> _clients = new();
    private readonly ITaskSchedulerService _service;

    public TimerBroadcaster(ITaskSchedulerService service)
    {
        _service = service;
        _service.RemainingTimeChanged += OnRemainingTimeChanged;
    }

    public async Task HandleAsync(WebSocket socket, CancellationToken ct)
    {
        var id = Guid.NewGuid();
        var client = new Client(socket, new SemaphoreSlim(1, 1));
        _clients[id] = client;

        try
        {
            await SendAsync(client, _service.GetRemainingTime(), _service.IsRunning, ct);

            var buffer = new byte[256];
            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(buffer, ct);
                if (result.MessageType == WebSocketMessageType.Close) break;
            }
        }
        catch (OperationCanceledException) { }
        catch (WebSocketException) { }
        finally
        {
            _clients.TryRemove(id, out _);
            if (socket.State == WebSocketState.CloseReceived)
            {
                try { await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None); }
                catch (WebSocketException) { }
            }
        }
    }

    private void OnRemainingTimeChanged(TimeSpan remaining) => _ = BroadcastAsync(remaining);

    private async Task BroadcastAsync(TimeSpan remaining) =>
        await Task.WhenAll(_clients.Values.Select(c => TrySendAsync(c, remaining)));

    private async Task TrySendAsync(Client client, TimeSpan remaining)
    {
        try { await SendAsync(client, remaining, _service.IsRunning, CancellationToken.None); }
        catch (Exception ex) when (ex is WebSocketException or ObjectDisposedException or InvalidOperationException) { }
    }

    private static async Task SendAsync(
        Client client,
        TimeSpan remaining,
        bool isRunning,
        CancellationToken ct)
    {
        if (client.Socket.State != WebSocketState.Open) return;

        var bytes = JsonSerializer.SerializeToUtf8Bytes(
            new TimerStateMessage("remaining", remaining.TotalSeconds, isRunning), Json);

        await client.SendLock.WaitAsync(ct);
        try { await client.Socket.SendAsync(bytes, WebSocketMessageType.Text, true, ct); }
        finally { client.SendLock.Release(); }
    }

    public void Dispose() => _service.RemainingTimeChanged -= OnRemainingTimeChanged;
}