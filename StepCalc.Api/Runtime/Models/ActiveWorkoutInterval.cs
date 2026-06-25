namespace StepCalc.Api.Runtime.Models;

public sealed class ActiveWorkoutInterval
{
    public required DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; set; }

    public required decimal SpeedKmh { get; init; }

    public ActiveWorkoutIntervalSnapshot ToSnapshot(DateTimeOffset snapshotAt)
    {
        var endedAt = EndedAt ?? snapshotAt;
        var duration = endedAt - StartedAt;
        var durationSeconds = Math.Max(0, (int)Math.Round(duration.TotalSeconds));
        var distanceKm = SpeedKmh * (decimal)duration.TotalHours;

        return new ActiveWorkoutIntervalSnapshot
        {
            StartedAt = StartedAt,
            EndedAt = EndedAt,
            DurationSeconds = durationSeconds,
            SpeedKmh = SpeedKmh,
            DistanceKm = distanceKm
        };
    }

    public CompletedWorkoutInterval ToCompletedInterval()
    {
        var endedAt = EndedAt
                      ?? throw new InvalidOperationException("Interval has not ended.");

        var duration = endedAt - StartedAt;
        var durationSeconds = (int)Math.Round(duration.TotalSeconds);
        var distanceKm = SpeedKmh * (decimal)duration.TotalHours;

        return new CompletedWorkoutInterval
        {
            StartedAt = StartedAt,
            EndedAt = endedAt,
            DurationSeconds = durationSeconds,
            SpeedKmh = SpeedKmh,
            DistanceKm = distanceKm
        };
    }
}
