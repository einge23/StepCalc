namespace StepCalc.Api.Features.WalkingPad.Dtos;

public sealed record WalkingPadStatusDto
{
    public required bool IsConnected { get; init; }

    public required decimal SpeedKmh { get; init; }

    public required decimal SpeedMph { get; init; }

    public required bool IsMoving { get; init; }

    public TimeSpan? ElapsedTime { get; init; }

    public decimal? DistanceKm { get; init; }

    public decimal? DistanceMiles { get; init; }

    public int? Steps { get; init; }

    public int? Calories { get; init; }

    public required DateTimeOffset Timestamp { get; init; }
}