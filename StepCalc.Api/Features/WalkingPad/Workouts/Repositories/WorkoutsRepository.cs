using System.Data;
using Dapper;
using StepCalc.Api.Data;
using StepCalc.Api.Features.WalkingPad.Workouts.Models;
using StepCalc.Api.Runtime.Models;

namespace StepCalc.Api.Features.WalkingPad.Workouts.Repositories;

public sealed class WorkoutsRepository(IDbConnectionFactory dbConnectionFactory)
    : IWorkoutsRepository
{
    public async Task<IReadOnlyList<Workout>> GetByProfileIdAsync(
        int profileId,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var command = new CommandDefinition(
            "workout.StoGetWorkoutsByProfileId",
            new { ProfileId = profileId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var workouts = await connection.QueryAsync<Workout>(command);

        return workouts.ToArray();
    }

    public async Task<WorkoutDetails?> GetByIdAsync(
        int workoutId,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var command = new CommandDefinition(
            "workout.StoGetWorkoutById",
            new { WorkoutId = workoutId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await using var results = await connection.QueryMultipleAsync(command);

        var workout = await results.ReadSingleOrDefaultAsync<Workout>();

        if (workout is null)
        {
            return null;
        }

        var intervals = await results.ReadAsync<WorkoutInterval>();

        return new WorkoutDetails
        {
            WorkoutId = workout.WorkoutId,
            ProfileId = workout.ProfileId,
            WorkoutState = workout.WorkoutState,
            StartedAt = workout.StartedAt,
            EndedAt = workout.EndedAt,
            DurationSeconds = workout.DurationSeconds,
            SpeedKmh = workout.SpeedKmh,
            DistanceKm = workout.DistanceKm,
            TotalDistanceKm = workout.TotalDistanceKm,
            TotalCalories = workout.TotalCalories,
            TotalSteps = workout.TotalSteps,
            Intervals = intervals.ToArray()
        };
    }

    public async Task<int> SaveCompletedWorkoutAsync(
        CompletedWorkout workout,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var intervalsTable = CreateIntervalsTable(workout);
            var lastInterval = workout.Intervals.LastOrDefault();

            var parameters = new DynamicParameters();
            parameters.Add("ProfileId", workout.ProfileId);
            parameters.Add("WorkoutState", "Completed");
            parameters.Add("StartedAt", workout.StartedAt);
            parameters.Add("EndedAt", workout.EndedAt);
            parameters.Add("DurationSeconds", workout.DurationSeconds);
            parameters.Add("SpeedKmh", lastInterval?.SpeedKmh ?? 0m);
            parameters.Add("DistanceKm", lastInterval?.DistanceKm ?? 0m);
            parameters.Add("TotalDistanceKm", workout.TotalDistanceKm);
            parameters.Add("TotalCalories", workout.TotalCalories);
            parameters.Add("TotalSteps", workout.TotalSteps);
            parameters.Add(
                "Intervals",
                intervalsTable.AsTableValuedParameter("workout.WorkoutIntervalData"));

            var command = new CommandDefinition(
                "workout.StoInsertWorkout",
                parameters,
                transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var workoutId = await connection.QuerySingleAsync<int>(command);

            await transaction.CommitAsync(cancellationToken);

            return workoutId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static DataTable CreateIntervalsTable(CompletedWorkout workout)
    {
        var intervalsTable = new DataTable();
        intervalsTable.Columns.Add("StartedAt", typeof(DateTimeOffset));
        intervalsTable.Columns.Add("EndedAt", typeof(DateTimeOffset));
        intervalsTable.Columns.Add("DurationSeconds", typeof(int));
        intervalsTable.Columns.Add("SpeedKmh", typeof(decimal));
        intervalsTable.Columns.Add("DistanceKm", typeof(decimal));

        foreach (var interval in workout.Intervals)
        {
            intervalsTable.Rows.Add(
                interval.StartedAt,
                interval.EndedAt,
                interval.DurationSeconds,
                interval.SpeedKmh,
                interval.DistanceKm);
        }

        return intervalsTable;
    }
}
