namespace StepCalc.Api.Features.WalkingPad.Workouts.Models;

public sealed class WorkoutInterval
{
    public int WorkoutIntervalId { get; set; }

    public int WorkoutId { get; set; }

    public DateTimeOffset StartedAt { get; set; }

    public DateTimeOffset? EndedAt { get; set; }

    public int DurationSeconds { get; set; }

    public decimal SpeedKmh { get; set; }
    
    public decimal DistanceKm { get; set; }
}