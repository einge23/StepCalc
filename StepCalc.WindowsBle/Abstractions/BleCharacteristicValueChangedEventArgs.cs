namespace StepCalc.WindowsBle.Abstractions;

public sealed class BleCharacteristicValueChangedEventArgs(
    Guid characteristicUuid,
    byte[] data,
    DateTimeOffset timestamp)
    : EventArgs
{
    public Guid CharacteristicUuid { get; } = characteristicUuid;

    public byte[] Data { get; } = data;

    public DateTimeOffset Timestamp { get; } = timestamp;
}