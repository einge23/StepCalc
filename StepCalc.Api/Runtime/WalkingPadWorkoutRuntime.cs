using Microsoft.Extensions.Options;
using StepCalc.Api.Features.WalkingPad.Workouts;
using StepCalc.Api.Options;
using StepCalc.Client.Abstractions;
using StepCalc.Client.Events;
using StepCalc.Protocol.Models;

namespace StepCalc.Api.Runtime;

public sealed class WalkingPadWorkoutRuntime : IWalkingPadWorkoutRuntime
{
    private readonly IWalkingPadRuntime _walkingPadRuntime;
    private readonly IWalkingPadClient _walkingPadClient;
    private readonly WalkingPadOptions _walkingPadOptions;
    private readonly ILogger<WalkingPadWorkoutRuntime> _logger;
    private readonly object _sync = new();

    private readonly List<WorkoutIntervalState> _intervals = [];
    private readonly List<WalkingPadWorkoutSession> _completedWorkouts = [];
    private WorkoutSessionState? _currentWorkout;

    public WalkingPadWorkoutRuntime(
        IWalkingPadRuntime walkingPadRuntime,
        IWalkingPadClient walkingPadClient,
        IOptions<WalkingPadOptions> walkingPadOptions,
        ILogger<WalkingPadWorkoutRuntime> logger)
    {
        _walkingPadRuntime = walkingPadRuntime;
        _walkingPadClient = walkingPadClient;
        _walkingPadOptions = walkingPadOptions.Value;
        _logger = logger;

        _walkingPadClient.StatusChanged += OnStatusChanged;
    }

    public WalkingPadWorkoutSession? CurrentWorkout
    {
        get
        {
            lock (_sync)
            {
                return _currentWorkout is null
                    ? null
                    : CreateSnapshot(_currentWorkout, DateTimeOffset.Now);
            }
        }
    }

    public IReadOnlyList<WalkingPadWorkoutSession> CompletedWorkouts
    {
        get
        {
            lock (_sync)
            {
                return _completedWorkouts.ToArray();
            }
        }
    }

    public async Task<WalkingPadWorkoutSession> StartWorkoutAsync(
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (_currentWorkout is not null)
            {
                throw new InvalidOperationException("A WalkingPad workout is already running.");
            }

            _intervals.Clear();
            _currentWorkout = new WorkoutSessionState(
                Guid.NewGuid(),
                DateTimeOffset.Now);
        }

        try
        {
            await _walkingPadRuntime.StartPollingAsync(cancellationToken);
            await _walkingPadRuntime.StartBeltAsync(cancellationToken);

            var currentStatus = _walkingPadRuntime.CurrentStatus;
            if (currentStatus is not null)
            {
                TrackStatus(currentStatus);
            }

            return CurrentWorkout!;
        }
        catch
        {
            lock (_sync)
            {
                _intervals.Clear();
                _currentWorkout = null;
            }

            throw;
        }
    }

    public async Task<WalkingPadWorkoutSession> StopCurrentWorkoutAsync(
        CancellationToken cancellationToken = default)
    {
        WorkoutSessionState workout;
        DateTimeOffset endedAt;

        lock (_sync)
        {
            if (_currentWorkout is null)
            {
                throw new InvalidOperationException("No WalkingPad workout is running.");
            }

            endedAt = DateTimeOffset.Now;
            workout = _currentWorkout with
            {
                EndedAt = endedAt
            };

            CloseCurrentInterval(endedAt);
        }

        try
        {
            await _walkingPadRuntime.StopBeltAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to stop WalkingPad belt after workout ended.");
        }

        lock (_sync)
        {
            var completed = CreateSnapshot(workout, endedAt);

            _completedWorkouts.Add(completed);
            _intervals.Clear();
            _currentWorkout = null;

            return completed;
        }
    }

    public WalkingPadWorkoutSession? GetWorkout(Guid workoutId)
    {
        lock (_sync)
        {
            if (_currentWorkout?.Id == workoutId)
            {
                return CreateSnapshot(_currentWorkout, DateTimeOffset.Now);
            }

            return _completedWorkouts.FirstOrDefault(workout => workout.Id == workoutId);
        }
    }

    private void OnStatusChanged(object? sender, WalkingPadStatusChangedEventArgs args)
    {
        TrackStatus(args.Status);
    }

    private void TrackStatus(WalkingPadStatus status)
    {
        lock (_sync)
        {
            if (_currentWorkout is null)
            {
                return;
            }

            var timestamp = status.Timestamp;

            if (_intervals.Count == 0)
            {
                _intervals.Add(new WorkoutIntervalState(
                    Guid.NewGuid(),
                    timestamp,
                    status.SpeedKmh));

                return;
            }

            var currentInterval = _intervals[^1];
            if (currentInterval.SpeedKmh == status.SpeedKmh)
            {
                return;
            }

            CloseCurrentInterval(timestamp);

            _intervals.Add(new WorkoutIntervalState(
                Guid.NewGuid(),
                timestamp,
                status.SpeedKmh));
        }
    }

    private void CloseCurrentInterval(DateTimeOffset endedAt)
    {
        if (_intervals.Count == 0)
        {
            return;
        }

        var currentInterval = _intervals[^1];
        if (currentInterval.EndedAt is not null)
        {
            return;
        }

        _intervals[^1] = currentInterval with
        {
            EndedAt = endedAt
        };
    }

    private WalkingPadWorkoutSession CreateSnapshot(
        WorkoutSessionState workout,
        DateTimeOffset snapshotAt)
    {
        var intervals = _intervals
            .Select(interval => CreateIntervalSnapshot(interval, snapshotAt))
            .ToArray();

        return new WalkingPadWorkoutSession
        {
            Id = workout.Id,
            State = workout.EndedAt is null
                ? WalkingPadWorkoutState.Running
                : WalkingPadWorkoutState.Completed,
            StartedAt = workout.StartedAt,
            EndedAt = workout.EndedAt,
            Intervals = intervals,
            TotalTime = intervals.Aggregate(
                TimeSpan.Zero,
                (total, interval) => total + interval.Duration),
            TotalDistanceKm = intervals.Sum(interval => interval.DistanceKm),
            TotalCalories = intervals.Sum(interval => interval.Calories)
        };
    }

    private WalkingPadWorkoutInterval CreateIntervalSnapshot(
        WorkoutIntervalState interval,
        DateTimeOffset snapshotAt)
    {
        var endedAt = interval.EndedAt ?? snapshotAt;
        var duration = endedAt - interval.StartedAt;

        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }

        var distanceKm = CalculateDistanceKm(interval.SpeedKmh, duration);

        return new WalkingPadWorkoutInterval
        {
            Id = interval.Id,
            StartedAt = interval.StartedAt,
            EndedAt = interval.EndedAt,
            SpeedKmh = interval.SpeedKmh,
            Duration = duration,
            DistanceKm = distanceKm,
            Calories = CalculateCalories(interval.SpeedKmh, duration)
        };
    }

    private static decimal CalculateDistanceKm(decimal speedKmh, TimeSpan duration)
    {
        return speedKmh * (decimal)duration.TotalHours;
    }

    private decimal CalculateCalories(decimal speedKmh, TimeSpan duration)
    {
        if (speedKmh <= 0m || duration <= TimeSpan.Zero)
        {
            return 0m;
        }

        var speedMetersPerMinute = speedKmh * 1000m / 60m;
        var vo2 = 0.1m * speedMetersPerMinute + 3.5m;
        var met = vo2 / 3.5m;
        var caloriesPerMinute = met * 3.5m * _walkingPadOptions.EstimatedUserWeightKg / 200m;

        return caloriesPerMinute * (decimal)duration.TotalMinutes;
    }

    private sealed record WorkoutSessionState(
        Guid Id,
        DateTimeOffset StartedAt)
    {
        public DateTimeOffset? EndedAt { get; init; }
    }

    private sealed record WorkoutIntervalState(
        Guid Id,
        DateTimeOffset StartedAt,
        decimal SpeedKmh)
    {
        public DateTimeOffset? EndedAt { get; init; }
    }
}
