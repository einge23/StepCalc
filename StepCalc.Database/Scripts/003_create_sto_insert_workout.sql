IF TYPE_ID(N'workout.WorkoutIntervalData') IS NULL
BEGIN
    EXEC(N'
        CREATE TYPE workout.WorkoutIntervalData AS TABLE
        (
            StartedAt       DATETIMEOFFSET,
            EndedAt         DATETIMEOFFSET,
            DurationSeconds INT,
            SpeedKmh        DECIMAL(6, 2),
            DistanceKm      DECIMAL(10, 3)
        );
    ');
END;
GO

CREATE OR ALTER PROCEDURE workout.StoInsertWorkout
    @ProfileId INT,
    @WorkoutState VARCHAR(32),
    @DurationSeconds INT,
    @SpeedKmh DECIMAL(6, 2),
    @DistanceKm DECIMAL(10, 3),
    @TotalDistanceKm DECIMAL(10, 3),
    @TotalCalories DECIMAL(10, 2),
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
            DurationSeconds,
            SpeedKmh,
            DistanceKm,
            TotalDistanceKm,
            TotalCalories
        )
    VALUES
        (
            @ProfileId,
            @WorkoutState,
            SYSDATETIMEOFFSET(),
            @DurationSeconds,
            @SpeedKmh,
            @DistanceKm,
            @TotalDistanceKm,
            @TotalCalories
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
