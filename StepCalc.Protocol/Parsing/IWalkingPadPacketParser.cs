using StepCalc.Protocol.Models;

namespace StepCalc.Protocol.Parsing;

public interface IWalkingPadPacketParser
{
    WalkingPadStatus? TryParseTreadmillData(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp);

    WalkingPadTrainingStatus? TryParseTrainingStatus(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp);

    WalkingPadStatus? TryParseWalkingPadStatus(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp);
}
