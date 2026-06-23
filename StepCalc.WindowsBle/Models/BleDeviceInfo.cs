namespace StepCalc.WindowsBle.Models;

public sealed record BleDeviceInfo
{
    public required ulong Address { get; init; }
    
    public required string AddressText { get; init; }
    
    public string? Name { get; init; }
    
    public int Rssi { get; init; }
    
    public bool IsConnectable { get; init; }

    public IReadOnlyList<Guid> ServiceUuids { get; init; } = [];
}