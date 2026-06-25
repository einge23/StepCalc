using StepCalc.Api.Features.Calculate.Constants;
using StepCalc.Api.Features.Calculate.Dtos;
using StepCalc.Api.Features.Calculate.Enums;
using StepCalc.Api.Features.Calculate.Services;
using StepCalc.Protocol.Models;

namespace StepCalc.Api.Runtime.Models;

public sealed class ActiveWorkout
{
    private readonly List<ActiveWorkoutInterval> _intervals = [];

    public required int ProfileId { get; init; }

    public required WalkingProfileDto Profile { get; init; }

    public required DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; set; }

    public void ApplyStatus(WalkingPadStatus status)
    {
        if (_intervals.Count == 0)
        {
            _intervals.Add(new ActiveWorkoutInterval
            {
                StartedAt = status.Timestamp,
                SpeedKmh = status.SpeedKmh
            });

            return;
        }

        var current = _intervals[^1];

        if (current.SpeedKmh == status.SpeedKmh)
        {
            return;
        }

        current.EndedAt = status.Timestamp;

        _intervals.Add(new ActiveWorkoutInterval
        {
            StartedAt = status.Timestamp,
            SpeedKmh = status.SpeedKmh
        });
    }

    public void CloseCurrentInterval(DateTimeOffset endedAt)
    {
        if (_intervals.Count == 0)
        {
            return;
        }

        _intervals[^1].EndedAt ??= endedAt;
    }

    public ActiveWorkoutSnapshot ToSnapshot(
        ICalculateStepsService calculateStepsService,
        DateTimeOffset snapshotAt)
    {
        var intervals = _intervals
            .Select(interval => interval.ToSnapshot(snapshotAt))
            .ToArray();

        var totalDistanceKm = intervals.Sum(interval => interval.DistanceKm);

        return new ActiveWorkoutSnapshot
        {
            ProfileId = ProfileId,
            StartedAt = StartedAt,
            EndedAt = EndedAt,
            DurationSeconds = Math.Max(0, (int)Math.Round((snapshotAt - StartedAt).TotalSeconds)),
            TotalDistanceKm = totalDistanceKm,
            TotalCalories = intervals.Sum(CalculateCalories),
            EstimatedSteps = CalculateSteps(intervals, calculateStepsService),
            Intervals = intervals
        };
    }

    public CompletedWorkout ToCompletedWorkout(ICalculateStepsService calculateStepsService)
    {
        var endedAt = EndedAt
                      ?? throw new InvalidOperationException("Workout has not ended.");

        var intervals = _intervals
            .Where(interval => interval.EndedAt is not null)
            .Select(interval => interval.ToCompletedInterval())
            .ToArray();

        var totalDistanceKm = intervals.Sum(interval => interval.DistanceKm);

        return new CompletedWorkout
        {
            ProfileId = ProfileId,
            StartedAt = StartedAt,
            EndedAt = endedAt,
            DurationSeconds = (int)Math.Round((endedAt - StartedAt).TotalSeconds),
            TotalDistanceKm = totalDistanceKm,
            TotalCalories = intervals.Sum(interval => CalculateCalories(interval)),
            TotalSteps = CalculateSteps(intervals, calculateStepsService),
            Intervals = intervals
        };
    }

    private static decimal CalculateCalories(ActiveWorkoutIntervalSnapshot interval)
    {
        return 0m;
    }

    private static decimal CalculateCalories(CompletedWorkoutInterval interval)
    {
        return 0m;
    }

    private int CalculateSteps(
        IEnumerable<ActiveWorkoutIntervalSnapshot> intervals,
        ICalculateStepsService calculateStepsService)
    {
        var steps = intervals.Sum(interval =>
            CalculateSteps(
                interval.DistanceKm,
                interval.SpeedKmh,
                calculateStepsService));

        return Math.Max(0, (int)Math.Round(steps, MidpointRounding.AwayFromZero));
    }

    private int CalculateSteps(
        IEnumerable<CompletedWorkoutInterval> intervals,
        ICalculateStepsService calculateStepsService)
    {
        var steps = intervals.Sum(interval =>
            CalculateSteps(
                interval.DistanceKm,
                interval.SpeedKmh,
                calculateStepsService));

        return Math.Max(0, (int)Math.Round(steps, MidpointRounding.AwayFromZero));
    }

    private decimal CalculateSteps(
        decimal distanceKm,
        decimal speedKmh,
        ICalculateStepsService calculateStepsService)
    {
        var distance = Profile.SystemOfMeasurement == SystemOfMeasurement.Imperial
            ? distanceKm / CalculateConstants.KilometersPerMile
            : distanceKm;

        return calculateStepsService.CalculateSteps(new CalculateStepsDto
        {
            Distance = distance,
            Profile = Profile with
            {
                Speed = speedKmh
            }
        });
    }
}
