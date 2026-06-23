using StepCalc.Protocol.Models;
using StepCalc.Protocol.Utilities;

namespace StepCalc.Protocol.Parsing;


public sealed class WalkingPadPacketParser : IWalkingPadPacketParser
{
    private const ushort MoreDataFlag = 1 << 0;
    private const ushort AverageSpeedPresentFlag = 1 << 1;
    private const ushort TotalDistancePresentFlag = 1 << 2;
    private const ushort InclinationPresentFlag = 1 << 3;
    private const ushort ElevationGainPresentFlag = 1 << 4;
    private const ushort InstantaneousPacePresentFlag = 1 << 5;
    private const ushort AveragePacePresentFlag = 1 << 6;
    private const ushort ExpendedEnergyPresentFlag = 1 << 7;
    private const ushort HeartRatePresentFlag = 1 << 8;
    private const ushort MetabolicEquivalentPresentFlag = 1 << 9;
    private const ushort ElapsedTimePresentFlag = 1 << 10;
    private const ushort RemainingTimePresentFlag = 1 << 11;
    private const ushort ForceOnBeltAndPowerOutputPresentFlag = 1 << 12;

    public WalkingPadStatus? TryParseTreadmillData(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp)
    {
        if (data.Length < 2)
        {
            return null;
        }

        var flags = ByteUtils.ReadUInt16LittleEndian(data, 0);
        var offset = 2;
        var speedKmh = 0m;

        if (!HasFlag(flags, MoreDataFlag))
        {
            if (!TryReadUInt16(data, ref offset, out var rawSpeed))
            {
                return null;
            }

            speedKmh = rawSpeed / 100m;
        }

        if (HasFlag(flags, AverageSpeedPresentFlag) &&
            !TrySkip(data, ref offset, 2))
        {
            return null;
        }

        decimal? distanceKm = null;

        if (HasFlag(flags, TotalDistancePresentFlag))
        {
            if (!TryReadUInt24(data, ref offset, out var distanceMeters))
            {
                return null;
            }

            distanceKm = distanceMeters / 1000m;
        }

        if (HasFlag(flags, InclinationPresentFlag) &&
            !TrySkip(data, ref offset, 4))
        {
            return null;
        }

        if (HasFlag(flags, ElevationGainPresentFlag) &&
            !TrySkip(data, ref offset, 4))
        {
            return null;
        }

        if (HasFlag(flags, InstantaneousPacePresentFlag) &&
            !TrySkip(data, ref offset, 1))
        {
            return null;
        }

        if (HasFlag(flags, AveragePacePresentFlag) &&
            !TrySkip(data, ref offset, 1))
        {
            return null;
        }

        int? calories = null;

        if (HasFlag(flags, ExpendedEnergyPresentFlag))
        {
            if (!TryReadUInt16(data, ref offset, out var totalEnergy))
            {
                return null;
            }

            calories = totalEnergy;

            if (!TrySkip(data, ref offset, 3))
            {
                return null;
            }
        }

        if (HasFlag(flags, HeartRatePresentFlag) &&
            !TrySkip(data, ref offset, 1))
        {
            return null;
        }

        if (HasFlag(flags, MetabolicEquivalentPresentFlag) &&
            !TrySkip(data, ref offset, 1))
        {
            return null;
        }

        TimeSpan? elapsedTime = null;

        if (HasFlag(flags, ElapsedTimePresentFlag))
        {
            if (!TryReadUInt16(data, ref offset, out var elapsedSeconds))
            {
                return null;
            }

            elapsedTime = TimeSpan.FromSeconds(elapsedSeconds);
        }

        if (HasFlag(flags, RemainingTimePresentFlag) &&
            !TrySkip(data, ref offset, 2))
        {
            return null;
        }

        if (HasFlag(flags, ForceOnBeltAndPowerOutputPresentFlag) &&
            !TrySkip(data, ref offset, 4))
        {
            return null;
        }

        return new WalkingPadStatus
        {
            Timestamp = timestamp,
            SpeedKmh = speedKmh,
            ElapsedTime = elapsedTime,
            DistanceKm = distanceKm,
            Calories = calories,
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

    public WalkingPadStatus? TryParseWalkingPadStatus(
        ReadOnlySpan<byte> data,
        DateTimeOffset timestamp)
    {
        if (data.Length < 18 ||
            data[0] != 0xF8 ||
            data[1] != 0xA2)
        {
            return null;
        }

        var rawSpeed = data[3];
        var elapsedSeconds = ByteUtils.ReadUInt24BigEndian(data, 5);
        var rawDistance = ByteUtils.ReadUInt24BigEndian(data, 8);
        var steps = ByteUtils.ReadUInt24BigEndian(data, 11);

        return new WalkingPadStatus
        {
            Timestamp = timestamp,
            SpeedKmh = rawSpeed / 10m,
            ElapsedTime = TimeSpan.FromSeconds(elapsedSeconds),
            DistanceKm = rawDistance / 100m,
            Steps = steps,
            RawHex = HexUtils.ToHex(data)
        };
    }

    private static bool HasFlag(ushort flags, ushort flag)
    {
        return (flags & flag) == flag;
    }

    private static bool TryReadUInt16(
        ReadOnlySpan<byte> data,
        ref int offset,
        out ushort value)
    {
        value = 0;

        if (!CanRead(data, offset, 2))
        {
            return false;
        }

        value = ByteUtils.ReadUInt16LittleEndian(data, offset);
        offset += 2;

        return true;
    }

    private static bool TryReadUInt24(
        ReadOnlySpan<byte> data,
        ref int offset,
        out int value)
    {
        value = 0;

        if (!CanRead(data, offset, 3))
        {
            return false;
        }

        value = ByteUtils.ReadUInt24LittleEndian(data, offset);
        offset += 3;

        return true;
    }

    private static bool TrySkip(ReadOnlySpan<byte> data, ref int offset, int length)
    {
        if (!CanRead(data, offset, length))
        {
            return false;
        }

        offset += length;

        return true;
    }

    private static bool CanRead(ReadOnlySpan<byte> data, int offset, int length)
    {
        return offset >= 0 && data.Length >= offset + length;
    }
}
