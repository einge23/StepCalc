namespace StepCalc.Api.Features.WalkingPad.Dtos;

public sealed record WalkingPadRuntimeStatusDto
{
    public required string ConnectionState { get; init; }

    public required bool IsConnected { get; init; }

    public required bool IsPolling { get; init; }

    public WalkingPadStatusDto? Status { get; init; }
}