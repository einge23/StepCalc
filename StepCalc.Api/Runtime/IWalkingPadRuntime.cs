using StepCalc.Client.Models;
using StepCalc.Protocol.Models;

namespace StepCalc.Api.Runtime;

public interface IWalkingPadRuntime
{
    WalkingPadConnectionState ConnectionState { get; }

    bool IsPolling { get; }

    WalkingPadStatus? CurrentStatus { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task StartPollingAsync(CancellationToken cancellationToken = default);

    Task StopPollingAsync(CancellationToken cancellationToken = default);

    Task RequestStatusAsync(CancellationToken cancellationToken = default);

    Task StartBeltAsync(CancellationToken cancellationToken = default);

    Task StopBeltAsync(CancellationToken cancellationToken = default);

    Task SetSpeedAsync(decimal speedKmh, CancellationToken cancellationToken = default);

    Task SetModeAsync(WalkingPadMode mode, CancellationToken cancellationToken = default);
}
