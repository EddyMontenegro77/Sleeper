using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;
using Sleeper.Infrastructure.Web.Contracts;

namespace Sleeper.Infrastructure.Web.Endpoints;

public static class TimerEndpoints
{
    private const long MaxSeconds = 7 * 24 * 60 * 60;

    private const string IconImage = """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" width="512" height="512" fill="none">
          <circle cx="12" cy="12" r="10.2" fill="#F8FAFE" />
          <circle cx="12" cy="12" r="10.2" stroke="#76A9FA" stroke-width="2.2" />
          <path d="M12 6.2V12H16.2" stroke="#76A9FA" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" />
        </svg>
        """;

    private const string ControlPage = """
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>Sleeper | Control</title>
          <style>
            :root { color-scheme: dark; font-family: system-ui, sans-serif; background: #111418; color: #ECEFF1; }
            * { box-sizing: border-box; }
            body { max-width: 620px; margin: 0 auto; padding: 28px 18px; }
            .page-header { display: flex; align-items: center; gap: 12px; }
            .page-header img { width: clamp(40px, 14vw, 56px); height: clamp(40px, 14vw, 56px); flex: 0 0 auto; }
            h1 { margin: 0; font-size: clamp(1.5rem, 7vw, 1.8rem); }
            .card { margin-top: 20px; padding: 22px; border: 1px solid #30363B; border-radius: 8px; background: #202020; }
            #remaining { margin: 8px 0; font-size: clamp(3rem, 15vw, 5rem); font-variant-numeric: tabular-nums; text-align: center; }
            #status { min-height: 1.5em; color: #ECEFF1; text-align: center; }
            label { display: block; margin: 14px 0 6px; color: #ECEFF1; }
            input, select, button { width: 100%; padding: 12px; border: 1px solid #42484D; border-radius: 8px; background: #202020; color: #ECEFF1; font: inherit; }
            .row { display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-top: 12px; }
            .duration-inputs { display: grid; grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr) auto minmax(0, 1fr); gap: 8px; align-items: center; }
            .duration-inputs input { min-width: 0; text-align: center; }
            .duration-separator { text-align: center; }
            .presets { display: grid; grid-template-columns: repeat(4, 1fr); gap: 8px; margin-top: 8px; }
            .quick-adjustments { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }
            .quick-adjustments[hidden] { display: none; }
            button { cursor: pointer; background: #202020; color: #99C1F1; font-weight: 600; }
            button.action { background: #4CAF50; color: #111418; border-color: #4CAF50; }
            button.preset { padding: 8px; }
            button.quick-adjust { color: #111418; border: 0; font-weight: 700; }
            button.minus-10 { background: #EF5350; }
            button.minus-5 { background: #FFA726; }
            button.minus-1 { background: #FF7043; }
            button.plus-1 { background: #9CCC65; }
            button.plus-5 { background: #66BB6A; }
            button.plus-10 { background: #43A047; }
            button:hover { filter: brightness(1.12); }
          </style>
        </head>
        <body>
          <header class="page-header">
            <img src="/sleeper-icon.svg" alt="" aria-hidden="true">
            <h1>Sleeper</h1>
          </header>
          <section class="card" aria-label="Timer status">
            <div id="remaining" aria-live="polite">--:--:--</div>
            <div id="status" role="status">Connecting…</div>
          </section>
          <section class="card" aria-label="Timer controls">
            <label for="action">Action when the timer ends</label>
            <select id="action">
              <option value="Shutdown">Shut down</option>
              <option value="Sleep">Sleep</option>
              <option value="Hibernate">Hibernate</option>
              <option value="Restart">Restart</option>
              <option value="LogOff">Log off</option>
            </select>
            <label id="duration-label">Duration (HH:MM:SS)</label>
            <div class="duration-inputs" role="group" aria-labelledby="duration-label">
              <input id="duration-hours" type="text" inputmode="numeric" maxlength="3" value="01" autocomplete="off" aria-label="Hours">
              <span class="duration-separator" aria-hidden="true">:</span>
              <input id="duration-minutes" type="text" inputmode="numeric" maxlength="2" value="00" autocomplete="off" aria-label="Minutes">
              <span class="duration-separator" aria-hidden="true">:</span>
              <input id="duration-seconds" type="text" inputmode="numeric" maxlength="2" value="00" autocomplete="off" aria-label="Seconds">
            </div>
            <label for="target-date-time">Target date and time (optional, 24-hour clock)</label>
            <input id="target-date-time" type="datetime-local" aria-describedby="target-date-time-help">
            <small id="target-date-time-help">Use 24-hour time (00:00–23:59).</small>
            <div class="presets" aria-label="Duration presets">
              <button class="preset" type="button" data-minutes="5">5 min</button>
              <button class="preset" type="button" data-minutes="10">10 min</button>
              <button class="preset" type="button" data-minutes="30">30 min</button>
              <button class="preset" type="button" data-minutes="60">60 min</button>
            </div>
            <div class="row">
              <button id="schedule" class="action">Schedule</button>
              <button id="cancel">Cancel</button>
            </div>
            <div class="row">
              <button id="pause">Pause</button>
              <button id="resume">Resume</button>
            </div>
            <div id="quick-controls" hidden>
              <label>Adjust running timer</label>
              <div class="quick-adjustments">
                <button class="quick-adjust minus-10" type="button" data-adjust-seconds="-600">−10 min</button>
                <button class="quick-adjust minus-5" type="button" data-adjust-seconds="-300">−5 min</button>
                <button class="quick-adjust minus-1" type="button" data-adjust-seconds="-60">−1 min</button>
                <button class="quick-adjust plus-1" type="button" data-adjust-seconds="60">+1 min</button>
                <button class="quick-adjust plus-5" type="button" data-adjust-seconds="300">+5 min</button>
                <button class="quick-adjust plus-10" type="button" data-adjust-seconds="600">+10 min</button>
              </div>
            </div>
          </section>
          <script>
            const token = new URLSearchParams(location.search).get('t') || '';
            const remaining = document.getElementById('remaining');
            const status = document.getElementById('status');
            const quickControls = document.getElementById('quick-controls');
            const durationInputs = {
              hours: document.getElementById('duration-hours'),
              minutes: document.getElementById('duration-minutes'),
              seconds: document.getElementById('duration-seconds')
            };
            const durationValue = () => [
              durationInputs.hours.value.padStart(2, '0'),
              durationInputs.minutes.value.padStart(2, '0'),
              durationInputs.seconds.value.padStart(2, '0')
            ].join(':');
            const setDuration = totalSeconds => {
              const [hours, minutes, seconds] = format(totalSeconds).split(':');
              durationInputs.hours.value = hours;
              durationInputs.minutes.value = minutes;
              durationInputs.seconds.value = seconds;
            };
            Object.values(durationInputs).forEach(input => {
              input.addEventListener('input', () => {
                input.value = input.value.replace(/\D/g, '').slice(0, Number(input.maxLength));
              });
            });
            let currentSeconds = null;
            const format = seconds => {
              const total = Math.max(0, Math.floor(seconds));
              const hours = Math.floor(total / 3600);
              const minutes = Math.floor(total % 3600 / 60);
              const secs = total % 60;
              return [hours, minutes, secs].map(value => String(value).padStart(2, '0')).join(':');
            };
            const showTime = seconds => {
              currentSeconds = Math.max(0, Math.floor(seconds));
              remaining.textContent = format(currentSeconds);
            };
            const parseDuration = value => {
              const match = /^(\d{2,3}):([0-5]\d):([0-5]\d)$/.exec(value.trim());
              if (!match) return null;
              const total = Number(match[1]) * 3600 + Number(match[2]) * 60 + Number(match[3]);
              return total >= 1 && total <= 604800 ? total : null;
            };
            const setRunning = running => { quickControls.hidden = !running; };
            document.querySelectorAll('[data-minutes]').forEach(button => {
              button.addEventListener('click', () => {
                setDuration(Number(button.dataset.minutes) * 60);
              });
            });
            async function command(path, body) {
              try {
                const response = await fetch(`/timer/${path}?t=${encodeURIComponent(token)}`, {
                  method: 'POST',
                  headers: { 'Content-Type': 'application/json' },
                  body: body === undefined ? undefined : JSON.stringify(body)
                });
                if (!response.ok) throw new Error(await response.text() || `HTTP error ${response.status}`);
                status.textContent = 'Command sent';
              } catch (error) {
                status.textContent = `Error: ${error.message}`;
              }
            }
            document.getElementById('schedule').addEventListener('click', () => {
              const targetDateTime = document.getElementById('target-date-time').value;
              let seconds;
              if (targetDateTime) {
                const target = new Date(targetDateTime);
                const remainingSeconds = (target.getTime() - Date.now()) / 1000;
                if (!Number.isFinite(remainingSeconds) || remainingSeconds <= 0 || remainingSeconds > 604800) {
                  status.textContent = 'The target date and time must be in the future and within 7 days.';
                  return;
                }
                seconds = Math.ceil(remainingSeconds);
                setDuration(seconds);
              } else {
                seconds = parseDuration(durationValue());
                if (seconds === null) {
                  status.textContent = 'Enter a duration between 00:00:01 and 168:00:00 in HH:MM:SS format.';
                  return;
                }
              }
              command('schedule', { action: document.getElementById('action').value, seconds });
            });
            document.getElementById('cancel').addEventListener('click', () => command('cancel'));
            document.getElementById('pause').addEventListener('click', () => command('pause'));
            document.getElementById('resume').addEventListener('click', () => command('resume'));
            document.querySelectorAll('[data-adjust-seconds]').forEach(button => {
              button.addEventListener('click', () => {
                const seconds = Number(button.dataset.adjustSeconds);
                command('adjust', { seconds });
              });
            });
            async function connect() {
              try {
                const scheme = location.protocol === 'https:' ? 'wss:' : 'ws:';
                const socket = new WebSocket(`${scheme}//${location.host}/ws?t=${encodeURIComponent(token)}`);
                socket.addEventListener('open', () => { status.textContent = 'Connected'; });
                socket.addEventListener('message', event => {
                  const message = JSON.parse(event.data);
                  if (message.type === 'remaining') {
                    showTime(message.seconds);
                    setRunning(message.isRunning);
                  }
                });
                socket.addEventListener('close', () => {
                  status.textContent = 'Connection lost; reconnecting…';
                  setTimeout(connect, 1500);
                });
                socket.addEventListener('error', () => socket.close());
              } catch (error) {
                status.textContent = `Connection error: ${error.message}`;
                setTimeout(connect, 1500);
              }
            }
            fetch(`/timer/?t=${encodeURIComponent(token)}`)
              .then(response => { if (!response.ok) throw new Error(`HTTP error ${response.status}`); return response.json(); })
              .then(message => { showTime(message.seconds); setRunning(message.isRunning); })
              .catch(error => { status.textContent = `Could not read the timer: ${error.message}`; });
            connect();
          </script>
        </body>
        </html>
        """;

    public static IEndpointRouteBuilder MapTimerEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/sleeper-icon.svg", () => Results.Content(IconImage, "image/svg+xml; charset=utf-8"));
        app.MapGet("/", () => Results.Content(ControlPage, "text/html; charset=utf-8"));

        var group = app.MapGroup("/timer");

        group.MapGet("/", (ITaskSchedulerService service) =>
            Results.Ok(new TimerStateMessage(
                "remaining",
                service.GetRemainingTime().TotalSeconds,
                service.IsRunning)));

        group.MapPost("/schedule", (ScheduleRequest request, ITaskSchedulerService service) =>
        {
            if (request.Seconds is <= 0 or > MaxSeconds)
                return Results.BadRequest("Invalid duration.");
            if (!TryParseKind(request.Action, out var kind))
                return Results.BadRequest("Invalid action.");

            service.ScheduleTask(new SystemAction(kind), request.Seconds);
            return Results.NoContent();
        });

        group.MapPost("/pause", (ITaskSchedulerService s) => { s.Pause(); return Results.NoContent(); });
        group.MapPost("/resume", (ITaskSchedulerService s) => { s.Resume(); return Results.NoContent(); });
        group.MapPost("/cancel", (ITaskSchedulerService s) => { s.Cancel(); return Results.NoContent(); });

        group.MapPost("/adjust", (AdjustRequest request, ITaskSchedulerService service) =>
        {
            if (request.Seconds is < -MaxSeconds or > MaxSeconds)
                return Results.BadRequest("Invalid adjustment.");

            service.Adjust(request.Seconds);
            return Results.NoContent();
        });

        return app;
    }

    private static bool TryParseKind(string? text, out SystemActionKind kind) =>
        Enum.TryParse(text, ignoreCase: true, out kind)
        && Enum.IsDefined(kind);
}