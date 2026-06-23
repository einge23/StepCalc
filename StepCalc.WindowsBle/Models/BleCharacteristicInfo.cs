namespace StepCalc.WindowsBle.Models;

public sealed record BleCharacteristicInfo
{
    public required Guid Uuid { get; init; }

    public required bool CanRead { get; init; }

    public required bool CanWrite { get; init; }

    public required bool CanWriteWithoutResponse { get; init; }

    public required bool CanNotify { get; init; }

    public required bool CanIndicate { get; init; }

    public required string PropertiesText { get; init; }
}