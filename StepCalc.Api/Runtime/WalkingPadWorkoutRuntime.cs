using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using StepCalc.Api.Features.Calculate.Services;
using StepCalc.Api.Features.Profiles.Mappers;
using StepCalc.Api.Features.Profiles.Repositories;
using StepCalc.Api.Features.WalkingPad;
using StepCalc.Api.Features.WalkingPad.Workouts.Repositories;
using StepCalc.Api.Options;
using StepCalc.Api.Runtime.Models;
using StepCalc.Client.Abstractions;
using StepCalc.Client.Events;

namespace StepCalc.Api.Runtime;

public sealed class WalkingPadWorkoutRuntime : IWalkingPadWorkoutRuntime
{
    private readonly IWalkingPadRuntime _walkingPadRuntime;
    private readonly IWalkingPadClient _walkingPadClient;
    private readonly WalkingPadOptions _walkingPadOptions;
    private readonly ILogger<WalkingPadWorkoutRuntime> _logger;
    private readonly IWorkoutsRepository _workoutRepository;
    private readonly IProfilesRepository _profilesRepository;
    private readonly ICalculateStepsService _calculateStepsService;
    private readonly IHubContext<WalkingPadHub> _hubContext;
    private readonly object _sync = new();

    private ActiveWorkout? _activeWorkout;

    public WalkingPadWorkoutRuntime(
        IWalkingPadRuntime walkingPadRuntime,
        IWalkingPadClient walkingPadClient,
        IOptions<WalkingPadOptions> walkingPadOptions,
        ILogger<WalkingPadWorkoutRuntime> logger,
        IWorkoutsRepository workoutRepository,
        IProfilesRepository profilesRepository,
        ICalculateStepsService calculateStepsService,
        IHubContext<WalkingPadHub> hubContext)
    {
        _walkingPadRuntime = walkingPadRuntime;
        _walkingPadClient = walkingPadClient;
        _walkingPadOptions = walkingPadOptions.Value;
        _logger = logger;
        _workoutRepository = workoutRepository;
        _profilesRepository = profilesRepository;
        _calculateStepsService = calculateStepsService;
        _hubContext = hubContext;

        _walkingPadClient.StatusChanged += OnStatusChanged;
    }

    public async Task StartWorkoutAsync(
        int profileId,
        CancellationToken cancellationToken = default)
    {
        var profile = await _profilesRepository.GetByIdAsync(profileId, cancellationToken)
                      ?? throw new KeyNotFoundException($"Profile {profileId} was not found.");

        if (!ProfileWalkingProfileMapper.TryToWalkingProfile(
                profile,
                speed: null,
                out var walkingProfile,
                out var error))
        {
            throw new InvalidOperationException(error);
        }

        lock (_sync)
        {
            if (_activeWorkout is not null)
            {
                throw new InvalidOperationException("A workout is already running.");
            }

            _activeWorkout = new ActiveWorkout
            {
                ProfileId = profileId,
                Profile = walkingProfile,
                StartedAt = DateTimeOffset.Now
            };
        }

        await _walkingPadRuntime.StartPollingAsync(cancellationToken);
        await _walkingPadRuntime.StartBeltAsync(cancellationToken);
    }
    
    public async Task<int> StopWorkoutAsync(
        CancellationToken cancellationToken = default)
    {
        ActiveWorkout workout;

        lock (_sync)
        {
            if (_activeWorkout is null)
            {
                throw new InvalidOperationException("No workout is running.");
            }

            var now = DateTimeOffset.Now;

            _activeWorkout.CloseCurrentInterval(now);
            _activeWorkout.EndedAt = now;

            workout = _activeWorkout;
            _activeWorkout = null;
        }

        await _walkingPadRuntime.StopBeltAsync(cancellationToken);

        var completedWorkout = workout.ToCompletedWorkout(_calculateStepsService);

        return await _workoutRepository.SaveCompletedWorkoutAsync(
            completedWorkout,
            cancellationToken);
    }
    
    private void OnStatusChanged(
        object? sender,
        WalkingPadStatusChangedEventArgs args)
    {
        ActiveWorkoutSnapshot? snapshot = null;

        lock (_sync)
        {
            if (_activeWorkout is null)
            {
                return;
            }

            _activeWorkout.ApplyStatus(args.Status);
            snapshot = _activeWorkout.ToSnapshot(
                _calculateStepsService,
                args.Status.Timestamp);
        }

        _ = BroadcastWorkoutSnapshotAsync(snapshot);
    }

    private async Task BroadcastWorkoutSnapshotAsync(ActiveWorkoutSnapshot snapshot)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync(
                "walkingPadWorkoutChanged",
                snapshot);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to broadcast walking pad workout update.");
        }
    }
}
