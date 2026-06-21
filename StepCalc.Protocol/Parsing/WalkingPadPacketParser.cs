using StepCalc.Protocol.Models;
using StepCalc.Protocol.Utilities;

namespace StepCalc.Protocol.Parsing;


public sealed class WalkingPadPacketParser : IWalkingPadPacketParser
{
    public WalkingPadStatus? TryParseTreadmillData(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp)
    {
        if (data.Length < 4)
        {
            return null;
        }
        
        var flags = ByteUtils.ReadUInt16LittleEndian(data, 0);
        var rawSpeed = ByteUtils.ReadUInt16LittleEndian(data, 2);

        var speedKmh = rawSpeed / 100m;

        // Start with only the field we have confirmed.
        // We can decode elapsed time, distance, calories, etc. once you collect more packets.
        return new WalkingPadStatus
        {
            Timestamp = timestamp,
            SpeedKmh = speedKmh,
            Flags = flags,
            RawHex = HexUtils.ToHex(data)
        };
    }

    public WalkingPadTrainingStatus? TryParseTrainingStatus(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp)
    {
        if (data.Length < 1)
        {
            return null;
        }

        return new WalkingPadTrainingStatus
        {
            Timestamp = timestamp,
            StatusCode = data[0],
            Extra = data.Length >= 2 ? data[1] : null,
            RawHex = HexUtils.ToHex(data)
        };
    }
}