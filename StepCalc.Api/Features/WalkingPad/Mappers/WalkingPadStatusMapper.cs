using StepCalc.Api.Features.WalkingPad.Dtos;
using StepCalc.Protocol.Models;

namespace StepCalc.Api.Features.WalkingPad.Mappers;

public static class WalkingPadStatusMapper
{
    public static WalkingPadStatusDto ToDto(
        WalkingPadStatus status,
        bool isConnected)
    {
        return new WalkingPadStatusDto
        {
            IsConnected = isConnected,
            SpeedKmh = status.SpeedKmh,
            SpeedMph = status.SpeedMph,
            IsMoving = status.IsMoving,
            ElapsedTime = status.ElapsedTime,
            DistanceKm = status.DistanceKm,
            DistanceMiles = status.DistanceMiles,
            Steps = status.Steps,
            Calories = status.Calories,
            Timestamp = status.Timestamp
        };
    }
}