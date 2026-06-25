IF SCHEMA_ID(N'workout') IS NULL
BEGIN
    EXEC(N'CREATE SCHEMA [workout]');
END;
GO

IF OBJECT_ID(N'workout.Workouts', N'U') IS NULL
BEGIN
    CREATE TABLE workout.Workouts
    (
        WorkoutId       INT            IDENTITY(1,1) NOT NULL CONSTRAINT PK_Workouts PRIMARY KEY,
        ProfileId       INT            NOT NULL,
        WorkoutState    VARCHAR(32)    NOT NULL,
        StartedAt       DATETIMEOFFSET NOT NULL CONSTRAINT DF_Workouts_StartedAt DEFAULT SYSDATETIMEOFFSET(),
        EndedAt         DATETIMEOFFSET NULL,
        DurationSeconds INT            NOT NULL,
        SpeedKmh        DECIMAL(6, 2)  NOT NULL,
        DistanceKm      DECIMAL(10, 3) NOT NULL,
        TotalDistanceKm DECIMAL(10, 3) NOT NULL,
        TotalCalories   DECIMAL(10, 2) NOT NULL,

        CONSTRAINT FK_Workouts_Profiles FOREIGN KEY (ProfileId)
            REFERENCES profile.Profiles(ProfileId),
        CONSTRAINT CK_Workouts_WorkoutState CHECK (WorkoutState IN ('Running', 'Completed'))
    );
END;
GO

IF OBJECT_ID(N'workout.WorkoutIntervals', N'U') IS NULL
BEGIN
    CREATE TABLE workout.WorkoutIntervals
    (
        WorkoutIntervalId INT            IDENTITY(1,1) NOT NULL CONSTRAINT PK_WorkoutIntervals PRIMARY KEY,
        WorkoutId         INT            NOT NULL,
        StartedAt         DATETIMEOFFSET NOT NULL CONSTRAINT DF_WorkoutIntervals_StartedAt DEFAULT SYSDATETIMEOFFSET(),
        EndedAt           DATETIMEOFFSET NULL,
        DurationSeconds   INT            NOT NULL,
        SpeedKmh          DECIMAL(6, 2)  NOT NULL,
        DistanceKm        DECIMAL(10, 3) NOT NULL,

        CONSTRAINT FK_WorkoutIntervals_Workouts FOREIGN KEY (WorkoutId)
            REFERENCES workout.Workouts(WorkoutId)
    );
END;
GO
