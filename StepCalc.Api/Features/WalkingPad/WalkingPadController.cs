using Microsoft.AspNetCore.Mvc;
using StepCalc.Api.Features.WalkingPad.Dtos;
using StepCalc.Api.Features.WalkingPad.Mappers;
using StepCalc.Api.Runtime;
using StepCalc.Client.Models;
using StepCalc.Protocol.Models;

namespace StepCalc.Api.Features.WalkingPad;

[ApiController]
[Route("api/walkingpad")]
public sealed class WalkingPadController(IWalkingPadRuntime runtime)
    : ControllerBase
{
    [HttpGet("status")]
    public ActionResult<WalkingPadRuntimeStatusDto> GetStatus()
    {
        return Ok(GetRuntimeStatus());
    }

    [HttpPost("connect")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> Connect(
        CancellationToken cancellationToken)
    {
        await runtime.ConnectAsync(cancellationToken);

        return Ok(GetRuntimeStatus());
    }

    [HttpPost("disconnect")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> Disconnect(
        CancellationToken cancellationToken)
    {
        await runtime.DisconnectAsync(cancellationToken);

        return Ok(GetRuntimeStatus());
    }

    [HttpPost("polling/start")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> StartPolling(
        CancellationToken cancellationToken)
    {
        await runtime.StartPollingAsync(cancellationToken);

        return Ok(GetRuntimeStatus());
    }

    [HttpPost("polling/stop")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> StopPolling(
        CancellationToken cancellationToken)
    {
        await runtime.StopPollingAsync(cancellationToken);

        return Ok(GetRuntimeStatus());
    }

    [HttpPost("status/request")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> RequestStatus(
        CancellationToken cancellationToken)
    {
        await runtime.RequestStatusAsync(cancellationToken);

        return Accepted(GetRuntimeStatus());
    }

    [HttpPost("belt/start")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> StartBelt(
        CancellationToken cancellationToken)
    {
        await runtime.StartBeltAsync(cancellationToken);

        return Accepted(GetRuntimeStatus());
    }

    [HttpPost("belt/stop")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> StopBelt(
        CancellationToken cancellationToken)
    {
        await runtime.StopBeltAsync(cancellationToken);

        return Accepted(GetRuntimeStatus());
    }

    [HttpPost("speed")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> SetSpeed(
        SetWalkingPadSpeedRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SpeedKmh is < 0m or > 6m)
        {
            return BadRequest(new
            {
                error = "WalkingPad speed must be between 0.0 and 6.0 km/h."
            });
        }

        await runtime.SetSpeedAsync(request.SpeedKmh, cancellationToken);

        return Accepted(GetRuntimeStatus());
    }

    [HttpPost("mode/{mode}")]
    public async Task<ActionResult<WalkingPadRuntimeStatusDto>> SetMode(
        WalkingPadMode mode,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(mode))
        {
            return BadRequest(new
            {
                error = "WalkingPad mode must be Auto, Manual, or Standby."
            });
        }

        await runtime.SetModeAsync(mode, cancellationToken);

        return Accepted(GetRuntimeStatus());
    }
    
    private WalkingPadRuntimeStatusDto GetRuntimeStatus()
    {
        var isConnected = runtime.ConnectionState == WalkingPadConnectionState.Connected;

        return new WalkingPadRuntimeStatusDto
        {
            ConnectionState = runtime.ConnectionState.ToString(),
            IsConnected = isConnected,
            IsPolling = runtime.IsPolling,
            Status = runtime.CurrentStatus is null
                ? null
                : WalkingPadStatusMapper.ToDto(runtime.CurrentStatus, isConnected)
        };
    }
}
