IF COL_LENGTH(N'workout.Workouts', N'TotalSteps') IS NULL
BEGIN
    ALTER TABLE workout.Workouts
    ADD TotalSteps INT NOT NULL CONSTRAINT DF_Workouts_TotalSteps DEFAULT 0;
END;
GO

CREATE OR ALTER PROCEDURE workout.StoInsertWorkout
    @ProfileId INT,
    @WorkoutState VARCHAR(32),
    @StartedAt DATETIMEOFFSET,
    @EndedAt DATETIMEOFFSET,
    @DurationSeconds INT,
    @SpeedKmh DECIMAL(6, 2),
    @DistanceKm DECIMAL(10, 3),
    @TotalDistanceKm DECIMAL(10, 3),
    @TotalCalories DECIMAL(10, 2),
    @TotalSteps INT,
    @Intervals workout.WorkoutIntervalData READONLY
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @WorkoutId INT;

    INSERT INTO workout.Workouts
        (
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
        )
    VALUES
        (
            @ProfileId,
            @WorkoutState,
            @StartedAt,
            @EndedAt,
            @DurationSeconds,
            @SpeedKmh,
            @DistanceKm,
            @TotalDistanceKm,
            @TotalCalories,
            @TotalSteps
        );

    SET @WorkoutId = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO workout.WorkoutIntervals
        (
            WorkoutId,
            StartedAt,
            EndedAt,
            DurationSeconds,
            SpeedKmh,
            DistanceKm
        )
    SELECT
        @WorkoutId,
        StartedAt,
        EndedAt,
        DurationSeconds,
        SpeedKmh,
        DistanceKm
    FROM @Intervals;

    SELECT @WorkoutId AS WorkoutId;
END;
GO
