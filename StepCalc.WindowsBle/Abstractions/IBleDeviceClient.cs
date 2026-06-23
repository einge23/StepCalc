using StepCalc.WindowsBle.Models;

namespace StepCalc.WindowsBle.Abstractions;

public interface IBleDeviceClient : IAsyncDisposable
{
    event EventHandler<BleCharacteristicValueChangedEventArgs>? ValueChanged;
    
    bool IsConnected { get; }
    
    string? DeviceName { get; }
    
    ulong? DeviceAddress { get; }
    
    Task ConnectAsync(
        ulong bluetoothAddress,
        CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<BleServiceInfo>> DiscoverServicesAsync(
        CancellationToken cancellationToken = default);
    
    Task SubscribeAsync(
        Guid characteristicUuid,
        CancellationToken cancellationToken = default);

    Task UnsubscribeAsync(
        Guid characteristicUuid,
        CancellationToken cancellationToken = default);

    Task<byte[]> ReadAsync(
        Guid characteristicUuid,
        CancellationToken cancellationToken = default);

    Task WriteAsync(
        Guid characteristicUuid,
        byte[] data,
        bool withoutResponse = true,
        CancellationToken cancellationToken = default);

    Task DisconnectAsync(
        CancellationToken cancellationToken = default);
}