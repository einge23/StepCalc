using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using StepCalc.WindowsBle.Abstractions;
using StepCalc.WindowsBle.Models;
using StepCalc.WindowsBle.Utilities;

namespace StepCalc.WindowsBle.Gatt;

public class WindowsBleDeviceClient : IBleDeviceClient
{
    private BluetoothLEDevice? _device;

    private readonly Dictionary<Guid, GattCharacteristic> _characteristicsByUuid = new();

    private readonly HashSet<Guid> _subscribedCharacteristicUuids = [];

    public event EventHandler<BleCharacteristicValueChangedEventArgs>? ValueChanged;

    public bool IsConnected =>
        _device?.ConnectionStatus == BluetoothConnectionStatus.Connected;

    public string? DeviceName => _device?.Name;

    public ulong? DeviceAddress => _device?.BluetoothAddress;

    public async Task ConnectAsync(
        ulong bluetoothAddress,
        CancellationToken cancellationToken = default)
    {
        await DisconnectAsync(cancellationToken);
        
        _device = await BluetoothLEDevice.FromBluetoothAddressAsync(bluetoothAddress)
            .AsTask(cancellationToken);
        
        if (_device is null)
        {
            throw new InvalidOperationException(
                $"Could not connect to BLE device with address {bluetoothAddress}.");
        }
    }

    public async Task<IReadOnlyList<BleServiceInfo>> DiscoverServicesAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        
        _characteristicsByUuid.Clear();
        
        var servicesResult = await _device!
            .GetGattServicesAsync(BluetoothCacheMode.Uncached)
            .AsTask(cancellationToken);

        if (servicesResult.Status != GattCommunicationStatus.Success)
        {
            throw new InvalidOperationException(
                $"Could not discover GATT services. Status: {servicesResult.Status}");
        }

        var services = new List<BleServiceInfo>();

        foreach (var service in servicesResult.Services)
        {
            var characteristicsResult = await service
                .GetCharacteristicsAsync(BluetoothCacheMode.Uncached)
                .AsTask(cancellationToken);
            
            if (characteristicsResult.Status != GattCommunicationStatus.Success)
            {
                continue;
            }

            var characteristicInfos = new List<BleCharacteristicInfo>();

            foreach (var characteristic in characteristicsResult.Characteristics)
            {
                _characteristicsByUuid[characteristic.Uuid] = characteristic;

                var properties = characteristic.CharacteristicProperties;
                
                characteristicInfos.Add(new BleCharacteristicInfo
                {
                    Uuid = characteristic.Uuid,
                    CanRead = properties.HasFlag(GattCharacteristicProperties.Read),
                    CanWrite = properties.HasFlag(GattCharacteristicProperties.Write),
                    CanWriteWithoutResponse = properties.HasFlag(GattCharacteristicProperties.WriteWithoutResponse),
                    CanNotify = properties.HasFlag(GattCharacteristicProperties.Notify),
                    CanIndicate = properties.HasFlag(GattCharacteristicProperties.Indicate),
                    PropertiesText = properties.ToString()
                });
            }
            
            services.Add(new BleServiceInfo
            {
                Uuid = service.Uuid,
                Characteristics = characteristicInfos
            });
        }

        return services;
    }

    public async Task SubscribeAsync(
        Guid characteristicUuid,
        CancellationToken cancellationToken = default)
    {
        var characteristic = GetCharacteristic(characteristicUuid);
        var properties = characteristic.CharacteristicProperties;
        
        var canNotify = properties.HasFlag(GattCharacteristicProperties.Notify);
        var canIndicate = properties.HasFlag(GattCharacteristicProperties.Indicate);
        
        if (!canNotify && !canIndicate)
        {
            throw new InvalidOperationException(
                $"Characteristic {characteristicUuid} does not support Notify or Indicate.");
        }
        
        if (_subscribedCharacteristicUuids.Contains(characteristicUuid))
        {
            return;
        }
        
        characteristic.ValueChanged += OnCharacteristicValueChanged;
        
        var cccdValue = canNotify
            ? GattClientCharacteristicConfigurationDescriptorValue.Notify
            : GattClientCharacteristicConfigurationDescriptorValue.Indicate;
        
        var status = await characteristic
            .WriteClientCharacteristicConfigurationDescriptorAsync(cccdValue)
            .AsTask(cancellationToken);
        
        if (status != GattCommunicationStatus.Success)
        {
            characteristic.ValueChanged -= OnCharacteristicValueChanged;

            throw new InvalidOperationException(
                $"Could not subscribe to {characteristicUuid}. Status: {status}");
        }

        _subscribedCharacteristicUuids.Add(characteristicUuid);
    }
    
    public async Task UnsubscribeAsync(
        Guid characteristicUuid,
        CancellationToken cancellationToken = default)
    {
        if (!_subscribedCharacteristicUuids.Contains(characteristicUuid))
        {
            return;
        }

        var characteristic = GetCharacteristic(characteristicUuid);

        characteristic.ValueChanged -= OnCharacteristicValueChanged;

        await characteristic
            .WriteClientCharacteristicConfigurationDescriptorAsync(
                GattClientCharacteristicConfigurationDescriptorValue.None)
            .AsTask(cancellationToken);

        _subscribedCharacteristicUuids.Remove(characteristicUuid);
    }
    
    public async Task<byte[]> ReadAsync(
        Guid characteristicUuid,
        CancellationToken cancellationToken = default)
    {
        var characteristic = GetCharacteristic(characteristicUuid);

        if (!characteristic.CharacteristicProperties.HasFlag(GattCharacteristicProperties.Read))
        {
            throw new InvalidOperationException(
                $"Characteristic {characteristicUuid} does not support Read.");
        }

        var result = await characteristic
            .ReadValueAsync(BluetoothCacheMode.Uncached)
            .AsTask(cancellationToken);

        if (result.Status != GattCommunicationStatus.Success)
        {
            throw new InvalidOperationException(
                $"Could not read characteristic {characteristicUuid}. Status: {result.Status}");
        }

        return BufferUtils.ToByteArray(result.Value);
    }
    
    public async Task WriteAsync(
        Guid characteristicUuid,
        byte[] data,
        bool withoutResponse = true,
        CancellationToken cancellationToken = default)
    {
        var characteristic = GetCharacteristic(characteristicUuid);
        var properties = characteristic.CharacteristicProperties;

        var writeOption = withoutResponse
            ? GattWriteOption.WriteWithoutResponse
            : GattWriteOption.WriteWithResponse;

        if (withoutResponse &&
            !properties.HasFlag(GattCharacteristicProperties.WriteWithoutResponse))
        {
            writeOption = GattWriteOption.WriteWithResponse;
        }

        if (writeOption == GattWriteOption.WriteWithResponse &&
            !properties.HasFlag(GattCharacteristicProperties.Write))
        {
            throw new InvalidOperationException(
                $"Characteristic {characteristicUuid} does not support Write.");
        }

        var status = await characteristic
            .WriteValueAsync(BufferUtils.ToBuffer(data), writeOption)
            .AsTask(cancellationToken);

        if (status != GattCommunicationStatus.Success)
        {
            throw new InvalidOperationException(
                $"Could not write to characteristic {characteristicUuid}. Status: {status}");
        }
    }
    
    public async Task DisconnectAsync(
        CancellationToken cancellationToken = default)
    {
        foreach (var characteristicUuid in _subscribedCharacteristicUuids.ToArray())
        {
            try
            {
                await UnsubscribeAsync(characteristicUuid, cancellationToken);
            }
            catch
            {
                // Ignore disconnect cleanup errors.
            }
        }

        _characteristicsByUuid.Clear();

        _device?.Dispose();
        _device = null;
    }
    
    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync();
    }
    
    private GattCharacteristic GetCharacteristic(Guid characteristicUuid)
    {
        EnsureConnected();

        if (!_characteristicsByUuid.TryGetValue(characteristicUuid, out var characteristic))
        {
            throw new InvalidOperationException(
                $"Characteristic {characteristicUuid} has not been discovered. Call DiscoverServicesAsync first.");
        }

        return characteristic;
    }
    
    private void EnsureConnected()
    {
        if (_device is null)
        {
            throw new InvalidOperationException("No BLE device is connected.");
        }
    }
    
    private void OnCharacteristicValueChanged(
        GattCharacteristic sender,
        GattValueChangedEventArgs args)
    {
        var data = BufferUtils.ToByteArray(args.CharacteristicValue);

        ValueChanged?.Invoke(
            this,
            new BleCharacteristicValueChangedEventArgs(
                sender.Uuid,
                data,
                DateTimeOffset.Now));
    }
}