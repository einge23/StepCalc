using StepCalc.Protocol.Parsing;

namespace StepCalc.Protocol.Tests.Tests;

public sealed class WalkingPadPacketParserTests
{
    [Fact]
    public void TryParseTreadmillData_ParsesSpeed()
    {
        var parser = new WalkingPadPacketParser();

        var packet = new byte[]
        {
            0x84, 0x24,
            0xA0, 0x00,
            0x00, 0x00, 0x00, 0x00,
            0x00, 0x00,
            0x18, 0x00,
            0x00, 0x00, 0x00
        };

        var status = parser.TryParseTreadmillData(packet, DateTimeOffset.UnixEpoch);

        Assert.NotNull(status);
        Assert.Equal(1.60m, status.SpeedKmh);
        Assert.Equal(0x2484, status.Flags);
    }

    [Fact]
    public void TryParseTrainingStatus_ParsesBasicStatus()
    {
        var parser = new WalkingPadPacketParser();

        var packet = new byte[]
        {
            0x01, 0x01
        };

        var status = parser.TryParseTrainingStatus(packet, DateTimeOffset.UnixEpoch);

        Assert.NotNull(status);
        Assert.Equal(0x01, status.StatusCode);
        Assert.Equal(0x01, status.Extra!.Value);
    }
}