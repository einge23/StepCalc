CREATE OR ALTER PROCEDURE workout.StoGetWorkoutsByProfileId
    @ProfileId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        WorkoutId,
        ProfileId,
        WorkoutState,
        StartedAt,
        EndedAt,
        DurationSeconds,
        SpeedKmh,
        DistanceKm,
        TotalDistanceKm,
        TotalCalories,
        TotalSteps
    FROM workout.Workouts
    WHERE ProfileId = @ProfileId
    ORDER BY StartedAt DESC, WorkoutId DESC;
END;
GO

CREATE OR ALTER PROCEDURE workout.StoGetWorkoutById
    @WorkoutId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        WorkoutId,
        ProfileId,
        WorkoutState,
        StartedAt,
        EndedAt,
        DurationSeconds,
        SpeedKmh,
        DistanceKm,
        TotalDistanceKm,
        TotalCalories,
        TotalSteps
    FROM workout.Workouts
    WHERE WorkoutId = @WorkoutId;

    SELECT
        WorkoutIntervalId,
        WorkoutId,
        StartedAt,
        EndedAt,
        DurationSeconds,
        SpeedKmh,
        DistanceKm
    FROM workout.WorkoutIntervals
    WHERE WorkoutId = @WorkoutId
    ORDER BY StartedAt, WorkoutIntervalId;
END;
GO
