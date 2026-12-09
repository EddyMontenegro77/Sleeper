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

    public static IEndpointRouteBuilder MapTimerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/timer");

        group.MapGet("/", (ITaskSchedulerService service) =>
            Results.Ok(new TimerStateMessage("remaining", service.GetRemainingTime().TotalSeconds)));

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
        && Enum.IsDefined(kind)
        && kind != SystemActionKind.Custom;
}