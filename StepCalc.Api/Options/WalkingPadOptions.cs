namespace StepCalc.Api.Options;

public sealed class WalkingPadOptions
{
    public required ulong BluetoothAddress { get; init; }

    public int PollingIntervalMilliseconds { get; init; } = 1000;

    public decimal EstimatedUserWeightKg { get; init; } = 75m;
}
