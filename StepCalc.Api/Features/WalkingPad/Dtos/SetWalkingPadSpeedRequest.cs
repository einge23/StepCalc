namespace StepCalc.Api.Features.WalkingPad.Dtos;

public sealed record SetWalkingPadSpeedRequest
{
    public required decimal SpeedKmh { get; init; }
}
