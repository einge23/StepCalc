namespace StepCalc.WindowsBle.Models;

public sealed record BleServiceInfo
{
    public required Guid Uuid { get; init; }

    public IReadOnlyList<BleCharacteristicInfo> Characteristics { get; init; } = [];
}