using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using StepCalc.Api.Features.WalkingPad;
using StepCalc.Api.Features.WalkingPad.Dtos;
using StepCalc.Api.Features.WalkingPad.Mappers;
using StepCalc.Api.Options;
using StepCalc.Client.Abstractions;
using StepCalc.Client.Events;
using StepCalc.Client.Models;
using StepCalc.Protocol.Models;

namespace StepCalc.Api.Runtime;

public class WalkingPadRuntime : IWalkingPadRuntime, IAsyncDisposable
{
    private readonly IWalkingPadClient _walkingPadClient;
    private readonly IHubContext<WalkingPadHub> _hubContext;
    private readonly WalkingPadOptions _walkingPadOptions;
    private readonly ILogger<WalkingPadRuntime> _logger;

    private readonly SemaphoreSlim _connectionLock = new(1, 1);
    public bool IsPolling { get; private set; }

    
    public WalkingPadRuntime(
        IWalkingPadClient walkingPadClient,
        IOptions<WalkingPadOptions> walkingPadOptions,
        IHubContext<WalkingPadHub> hubContext,
        ILogger<WalkingPadRuntime> logger)
    {
        _walkingPadClient = walkingPadClient;
        _walkingPadOptions = walkingPadOptions.Value;
        _hubContext = hubContext;
        _logger = logger;

        _walkingPadClient.StatusChanged += OnStatusChanged;
    }
    
    private void OnStatusChanged(object? sender, WalkingPadStatusChangedEventArgs args)
    {
        CurrentStatus = args.Status;

        var dto = WalkingPadStatusMapper.ToDto(
            args.Status,
            ConnectionState == WalkingPadConnectionState.Connected);

        _ = BroadcastStatusAsync(dto);
    }
    
    private async Task BroadcastStatusAsync(WalkingPadStatusDto status)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync(
                "walkingPadStatusChanged",
                status);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to broadcast WalkingPad status.");
        }
    }
    
    public WalkingPadConnectionState ConnectionState =>
        _walkingPadClient.ConnectionState;
    
    public WalkingPadStatus? CurrentStatus { get; private set; }

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        await _connectionLock.WaitAsync(cancellationToken);

        try
        {
            if (_walkingPadClient.ConnectionState == WalkingPadConnectionState.Connected)
            {
                return;
            }

            await _walkingPadClient.ConnectAsync(
                _walkingPadOptions.BluetoothAddress,
                cancellationToken);
        }
        finally
        {
            _connectionLock.Release();
        }
    }
    
    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        await _connectionLock.WaitAsync(cancellationToken);

        try
        {
            if (_walkingPadClient.ConnectionState == WalkingPadConnectionState.Disconnected)
            {
                return;
            }

            await _walkingPadClient.DisconnectAsync(cancellationToken);
            CurrentStatus = null;
        }
        finally
        {
            _connectionLock.Release();
        }
    }
    
    public async Task StartPollingAsync(CancellationToken cancellationToken = default)
    {
        if (_walkingPadClient.ConnectionState != WalkingPadConnectionState.Connected)
        {
            await ConnectAsync(cancellationToken);
        }

        await _walkingPadClient.StartPollingAsync(cancellationToken);

        IsPolling = true;
    }

    public async Task StopPollingAsync(CancellationToken cancellationToken = default)
    {
        await _walkingPadClient.StopPollingAsync(cancellationToken);

        IsPolling = false;
    }

    public Task RequestStatusAsync(CancellationToken cancellationToken = default)
    {
        return _walkingPadClient.RequestStatusAsync(cancellationToken);
    }

    public async Task StartBeltAsync(CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        await _walkingPadClient.StartBeltAsync(cancellationToken);
    }

    public async Task StopBeltAsync(CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        await _walkingPadClient.StopBeltAsync(cancellationToken);
    }

    public async Task SetSpeedAsync(
        decimal speedKmh,
        CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        await _walkingPadClient.SetSpeedAsync(speedKmh, cancellationToken);
    }

    public async Task SetModeAsync(
        WalkingPadMode mode,
        CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        await _walkingPadClient.SetModeAsync(mode, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        _walkingPadClient.StatusChanged -= OnStatusChanged;

        try
        {
            await _walkingPadClient.DisposeAsync();
        }
        finally
        {
            _connectionLock.Dispose();
        }
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (_walkingPadClient.ConnectionState != WalkingPadConnectionState.Connected)
        {
            await ConnectAsync(cancellationToken);
        }
    }
}
