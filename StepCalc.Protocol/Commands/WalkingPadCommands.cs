using StepCalc.Protocol.Models;

namespace StepCalc.Protocol.Commands;

public static class WalkingPadCommands
{
    /// <summary>
    /// Requests the treadmill to refresh/publish its current status.
    /// You discovered this works when written to FFC2.
    /// </summary>
    public static ReadOnlySpan<byte> StatusRequest =>
    [
        0xF7, 0xA2, 0x00, 0x00, 0xA2, 0xFD
    ];

    public static byte[] CreateStatusRequest()
    {
        return StatusRequest.ToArray();
    }

    public static byte[] CreateStartCommand()
    {
        return CreateStateCommand(command: 0x04, value: 0x01);
    }

    public static byte[] CreateStopCommand()
    {
        return CreateSetSpeedCommand(0m);
    }

    public static byte[] CreateSetSpeedCommand(decimal speedKmh)
    {
        if (speedKmh is < 0m or > 6m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(speedKmh),
                speedKmh,
                "WalkingPad speed must be between 0.0 and 6.0 km/h.");
        }

        var speedTenths = decimal.ToByte(
            decimal.Round(speedKmh * 10m, 0, MidpointRounding.AwayFromZero));

        return CreateStateCommand(command: 0x01, speedTenths);
    }

    public static byte[] CreateSetModeCommand(WalkingPadMode mode)
    {
        return CreateStateCommand(command: 0x02, (byte)mode);
    }

    public static byte[] CreateFtmsRequestControlCommand()
    {
        return [0x00];
    }

    public static byte[] CreateFtmsStartOrResumeCommand()
    {
        return [0x07];
    }

    public static byte[] CreateFtmsStopCommand()
    {
        return [0x08, 0x01];
    }

    public static byte[] CreateFtmsSetTargetSpeedCommand(decimal speedKmh)
    {
        if (speedKmh is < 0m or > 6m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(speedKmh),
                speedKmh,
                "WalkingPad speed must be between 0.0 and 6.0 km/h.");
        }

        var speedHundredths = decimal.ToUInt16(
            decimal.Round(speedKmh * 100m, 0, MidpointRounding.AwayFromZero));

        return
        [
            0x02,
            (byte)(speedHundredths & 0xFF),
            (byte)(speedHundredths >> 8)
        ];
    }

    private static byte[] CreateStateCommand(byte command, byte value)
    {
        return CreateCommand(subject: 0xA2, command, [value]);
    }

    private static byte[] CreateCommand(byte subject, byte command, ReadOnlySpan<byte> payload)
    {
        var bytes = new byte[5 + payload.Length];
        bytes[0] = 0xF7;
        bytes[1] = subject;
        bytes[2] = command;
        payload.CopyTo(bytes.AsSpan(3));
        bytes[^2] = CalculateChecksum(bytes.AsSpan(1, bytes.Length - 3));
        bytes[^1] = 0xFD;

        return bytes;
    }

    private static byte CalculateChecksum(ReadOnlySpan<byte> bytes)
    {
        var checksum = 0;

        foreach (var value in bytes)
        {
            checksum = (checksum + value) & 0xFF;
        }

        return (byte)checksum;
    }
}
