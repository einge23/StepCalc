using System;
using StepCalc.Protocol.Parsing;
using Xunit;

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
    public void TryParseTreadmillData_ParsesOptionalWorkoutFields()
    {
        var parser = new WalkingPadPacketParser();

        var packet = new byte[]
        {
            0x84, 0x04,
            0xFA, 0x00,
            0x39, 0x30, 0x00,
            0x7B, 0x00,
            0xF4, 0x01,
            0x08,
            0x2C, 0x01
        };

        var status = parser.TryParseTreadmillData(packet, DateTimeOffset.UnixEpoch);

        Assert.NotNull(status);
        Assert.Equal(2.50m, status.SpeedKmh);
        Assert.Equal(12.345m, status.DistanceKm);
        Assert.Equal(123, status.Calories);
        Assert.Equal(TimeSpan.FromSeconds(300), status.ElapsedTime);
    }

    [Fact]
    public void TryParseTreadmillData_ParsesElapsedTimeFromExistingPacketShape()
    {
        var parser = new WalkingPadPacketParser();

        var packet = new byte[]
        {
            0x84, 0x24,
            0xA0, 0x00,
            0x00, 0x00, 0x00,
            0x00, 0x00,
            0x00, 0x00,
            0x00,
            0x18, 0x00,
            0x00, 0x00, 0x00
        };

        var status = parser.TryParseTreadmillData(packet, DateTimeOffset.UnixEpoch);

        Assert.NotNull(status);
        Assert.Equal(1.60m, status.SpeedKmh);
        Assert.Equal(0m, status.DistanceKm);
        Assert.Equal(0, status.Calories);
        Assert.Equal(TimeSpan.FromSeconds(24), status.ElapsedTime);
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

    [Fact]
    public void TryParseWalkingPadStatus_ParsesCustomStatus()
    {
        var parser = new WalkingPadPacketParser();

        var packet = new byte[]
        {
            0xF8, 0xA2,
            0x01,
            0x19,
            0x01,
            0x00, 0x01, 0x2C,
            0x00, 0x00, 0x7B,
            0x00, 0x12, 0x34,
            0x00,
            0x00,
            0x00,
            0x00
        };

        var status = parser.TryParseWalkingPadStatus(packet, DateTimeOffset.UnixEpoch);

        Assert.NotNull(status);
        Assert.Equal(2.5m, status.SpeedKmh);
        Assert.Equal(TimeSpan.FromSeconds(300), status.ElapsedTime);
        Assert.Equal(1.23m, status.DistanceKm);
        Assert.Equal(0x1234, status.Steps);
    }
}
