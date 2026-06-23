IF SCHEMA_ID(N'profile') IS NULL
BEGIN
    EXEC(N'CREATE SCHEMA [profile]');
END;
GO

IF OBJECT_ID(N'profile.Profiles', N'U') IS NULL
BEGIN
    CREATE TABLE profile.Profiles
    (
        ProfileId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Profiles PRIMARY KEY,
        Name VARCHAR(100) NOT NULL,
        Gender VARCHAR(32) NOT NULL,
        Height DECIMAL(6,2) NOT NULL,
        Weight DECIMAL(6,2) NOT NULL,
        SystemOfMeasure VARCHAR(32) NOT NULL,
        CreatedAt DATETIMEOFFSET NOT NULL CONSTRAINT DF_Profiles_CreatedAt DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT CK_Profiles_Gender CHECK (Gender IN ('Male', 'Female')),
        CONSTRAINT CK_Profiles_SystemOfMeasure CHECK (SystemOfMeasure IN ('Metric', 'Imperial'))
    );
END;
GO
