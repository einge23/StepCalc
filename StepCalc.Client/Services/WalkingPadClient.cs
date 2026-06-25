using StepCalc.Client.Abstractions;
using StepCalc.Client.Constants;
using StepCalc.Client.Events;
using StepCalc.Client.Models;
using StepCalc.Protocol.Commands;
using StepCalc.Protocol.Models;
using StepCalc.Protocol.Parsing;
using StepCalc.WindowsBle.Abstractions;

namespace StepCalc.Client.Services;

public class WalkingPadClient : IWalkingPadClient
{
    private readonly IBleDeviceClient _bleDeviceClient;
    private readonly IWalkingPadPacketParser _packetParser;
    private readonly WalkingPadClientOptions _options;

    private CancellationTokenSource? _pollingCts;
    private Task? _pollingTask;

    public WalkingPadClient(
        IBleDeviceClient bleDeviceClient,
        IWalkingPadPacketParser packetParser,
        WalkingPadClientOptions? options = null)
    {
        _bleDeviceClient = bleDeviceClient;
        _packetParser = packetParser;
        _options = options ?? new WalkingPadClientOptions();

        _bleDeviceClient.ValueChanged += OnBleValueChanged;
    }
    
    public event EventHandler<WalkingPadStatusChangedEventArgs>? StatusChanged;

    public event EventHandler<WalkingPadConnectionChangedEventArgs>? ConnectionStateChanged;

    public WalkingPadConnectionState ConnectionState { get; private set; } =
        WalkingPadConnectionState.Disconnected;

    public WalkingPadStatus? CurrentStatus { get; private set; }

    public async Task ConnectAsync(
        ulong bluetoothAddress,
        CancellationToken cancellationToken = default)
    {
        SetConnectionState(WalkingPadConnectionState.Connecting);

        try
        {
            await _bleDeviceClient.ConnectAsync(bluetoothAddress, cancellationToken);

            await _bleDeviceClient.DiscoverServicesAsync(cancellationToken);

            await SubscribeToWalkingPadCharacteristicsAsync(cancellationToken);

            SetConnectionState(WalkingPadConnectionState.Connected);
        }
        catch
        {
            SetConnectionState(WalkingPadConnectionState.Faulted);
            throw;
        }
    }
    
    public async Task DisconnectAsync(
        CancellationToken cancellationToken = default)
    {
        SetConnectionState(WalkingPadConnectionState.Disconnecting);

        await StopPollingAsync(cancellationToken);

        await _bleDeviceClient.DisconnectAsync(cancellationToken);

        CurrentStatus = null;

        SetConnectionState(WalkingPadConnectionState.Disconnected);
    }
    
    public Task StartPollingAsync(
        CancellationToken cancellationToken = default)
    {
        if (_pollingTask is not null && !_pollingTask.IsCompleted)
        {
            return Task.CompletedTask;
        }

        _pollingCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        _pollingTask = Task.Run(
            () => PollStatusLoopAsync(_pollingCts.Token),
            CancellationToken.None);

        return Task.CompletedTask;
    }
    
    public async Task StopPollingAsync(
        CancellationToken cancellationToken = default)
    {
        if (_pollingCts is null)
        {
            return;
        }

        await _pollingCts.CancelAsync();

        if (_pollingTask is not null)
        {
            try
            {
                await _pollingTask;
            }
            catch (OperationCanceledException)
            {
                // Expected.
            }
            catch (ObjectDisposedException) when (_pollingCts.IsCancellationRequested)
            {
                // Expected when shutdown cancels polling while a WinRT BLE write is in flight.
            }
        }

        _pollingCts.Dispose();
        _pollingCts = null;
        _pollingTask = null;
    }
    
    public Task RequestStatusAsync(
        CancellationToken cancellationToken = default)
    {
        return WriteWalkingPadCommandAsync(
            WalkingPadCommands.CreateStatusRequest(),
            cancellationToken);
    }

    public Task StartBeltAsync(
        CancellationToken cancellationToken = default)
    {
        return WriteFtmsControlCommandsAsync(
            [
                WalkingPadCommands.CreateFtmsRequestControlCommand(),
                WalkingPadCommands.CreateFtmsStartOrResumeCommand()
            ],
            cancellationToken);
    }

    public Task StopBeltAsync(
        CancellationToken cancellationToken = default)
    {
        return WriteFtmsControlCommandsAsync(
            [
                WalkingPadCommands.CreateFtmsRequestControlCommand(),
                WalkingPadCommands.CreateFtmsStopCommand()
            ],
            cancellationToken);
    }

    public Task SetSpeedAsync(
        decimal speedKmh,
        CancellationToken cancellationToken = default)
    {
        return WriteFtmsControlCommandsAsync(
            [
                WalkingPadCommands.CreateFtmsRequestControlCommand(),
                WalkingPadCommands.CreateFtmsSetTargetSpeedCommand(speedKmh)
            ],
            cancellationToken);
    }

    public Task SetModeAsync(
        WalkingPadMode mode,
        CancellationToken cancellationToken = default)
    {
        return WriteWalkingPadCommandAsync(
            WalkingPadCommands.CreateSetModeCommand(mode),
            cancellationToken);
    }
    
    public async ValueTask DisposeAsync()
    {
        _bleDeviceClient.ValueChanged -= OnBleValueChanged;

        await StopPollingAsync();

        await _bleDeviceClient.DisposeAsync();
    }
    
    private async Task SubscribeToWalkingPadCharacteristicsAsync(
        CancellationToken cancellationToken)
    {
        await _bleDeviceClient.SubscribeAsync(
            WalkingPadBleUuids.TreadmillData,
            cancellationToken);

        await _bleDeviceClient.SubscribeAsync(
            WalkingPadBleUuids.TrainingStatus,
            cancellationToken);

        await _bleDeviceClient.SubscribeAsync(
            WalkingPadBleUuids.WalkingPadNotify,
            cancellationToken);
    }

    private Task WriteWalkingPadCommandAsync(
        byte[] command,
        CancellationToken cancellationToken)
    {
        return _bleDeviceClient.WriteAsync(
            WalkingPadBleUuids.WalkingPadWrite,
            command,
            withoutResponse: true,
            cancellationToken);
    }

    private async Task WriteFtmsControlCommandsAsync(
        IReadOnlyList<byte[]> commands,
        CancellationToken cancellationToken)
    {
        foreach (var command in commands)
        {
            await _bleDeviceClient.WriteAsync(
                WalkingPadBleUuids.FitnessMachineControlPoint,
                command,
                withoutResponse: false,
                cancellationToken);
        }
    }
    
    private async Task PollStatusLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await RequestStatusAsync(cancellationToken);

                await Task.Delay(_options.PollingInterval, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected.
        }
        catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected when shutdown cancels polling while a WinRT BLE write is in flight.
        }
    }
    
    private void OnBleValueChanged(
        object? sender,
        BleCharacteristicValueChangedEventArgs args)
    {
        if (args.CharacteristicUuid == WalkingPadBleUuids.TreadmillData)
        {
            var status = _packetParser.TryParseTreadmillData(
                args.Data,
                args.Timestamp);

            if (status is not null)
            {
                UpdateCurrentStatus(status);
            }

            return;
        }

        if (args.CharacteristicUuid == WalkingPadBleUuids.TrainingStatus)
        {
            var trainingStatus = _packetParser.TryParseTrainingStatus(
                args.Data,
                args.Timestamp);

            return;
        }

        if (args.CharacteristicUuid == WalkingPadBleUuids.WalkingPadNotify)
        {
            var status = _packetParser.TryParseWalkingPadStatus(
                args.Data,
                args.Timestamp);

            if (status is not null)
            {
                UpdateCurrentStatus(status);
            }

            return;
        }
    }

    private void UpdateCurrentStatus(WalkingPadStatus status)
    {
        CurrentStatus = MergeStatus(CurrentStatus, status);

        StatusChanged?.Invoke(
            this,
            new WalkingPadStatusChangedEventArgs(CurrentStatus));
    }

    private static WalkingPadStatus MergeStatus(
        WalkingPadStatus? previous,
        WalkingPadStatus next)
    {
        if (previous is null)
        {
            return next;
        }

        return next with
        {
            ElapsedTime = next.ElapsedTime ?? previous.ElapsedTime,
            DistanceKm = next.DistanceKm ?? previous.DistanceKm,
            Steps = next.Steps ?? previous.Steps,
            Calories = next.Calories ?? previous.Calories
        };
    }
    
    private void SetConnectionState(WalkingPadConnectionState state)
    {
        if (ConnectionState == state)
        {
            return;
        }

        ConnectionState = state;

        ConnectionStateChanged?.Invoke(
            this,
            new WalkingPadConnectionChangedEventArgs(state));
    }
}
