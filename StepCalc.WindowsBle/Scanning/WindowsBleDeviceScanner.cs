using Windows.Devices.Bluetooth.Advertisement;
using StepCalc.WindowsBle.Abstractions;
using StepCalc.WindowsBle.Models;
using StepCalc.WindowsBle.Utilities;

namespace StepCalc.WindowsBle.Scanning;

public sealed class WindowsBleDeviceScanner : IBleDeviceScanner
{
    private readonly Dictionary<ulong, DateTimeOffset> _lastSeenByAddress = new();

    private BluetoothLEAdvertisementWatcher? _watcher;

    public event EventHandler<BleDeviceInfo>? DeviceDiscovered;

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (_watcher is not null)
        {
            return Task.CompletedTask;
        }

        _watcher = new BluetoothLEAdvertisementWatcher
        {
            ScanningMode = BluetoothLEScanningMode.Active
        };

        _watcher.Received += OnAdvertisementReceived;
        _watcher.Start();
        
        return Task.CompletedTask;
    }
    
    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (_watcher is null)
        {
            return Task.CompletedTask;
        }

        _watcher.Received -= OnAdvertisementReceived;
        _watcher.Stop();
        _watcher = null;

        return Task.CompletedTask;
    }

    private void OnAdvertisementReceived(
        BluetoothLEAdvertisementWatcher sender,
        BluetoothLEAdvertisementReceivedEventArgs args)
    {
        var now = DateTimeOffset.Now;

        if (_lastSeenByAddress.TryGetValue(args.BluetoothAddress, out var lastSeen) &&
            now - lastSeen < TimeSpan.FromSeconds(2))
        {
            return;
        }
        
        _lastSeenByAddress[args.BluetoothAddress] = now;

        var advertisement = args.Advertisement;

        var deviceInfo = new BleDeviceInfo
        {
            Address = args.BluetoothAddress,
            AddressText = BufferUtils.FormatBluetoothAddress(args.BluetoothAddress),
            Name = string.IsNullOrWhiteSpace(advertisement.LocalName)
                ? null
                : advertisement.LocalName,
            Rssi = args.RawSignalStrengthInDBm,
            IsConnectable = args.IsConnectable,
            ServiceUuids = advertisement.ServiceUuids.ToArray()
        };
        
        DeviceDiscovered?.Invoke(this, deviceInfo);
    }
}