namespace Sleeper.Infrastructure.Web.Contracts;

public sealed record ScheduleRequest(string Action, long Seconds);
public sealed record AdjustRequest(long Seconds);
public sealed record TimerStateMessage(string Type, double Seconds, bool IsRunning = false);
