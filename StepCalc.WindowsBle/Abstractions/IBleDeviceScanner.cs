using StepCalc.WindowsBle.Models;

namespace StepCalc.WindowsBle.Abstractions;

public interface IBleDeviceScanner
{
    event EventHandler<BleDeviceInfo?> DeviceDiscovered;
    
    Task StartAsync(CancellationToken cancellationToken = default);
    
    Task StopAsync(CancellationToken cancellationToken = default);
}