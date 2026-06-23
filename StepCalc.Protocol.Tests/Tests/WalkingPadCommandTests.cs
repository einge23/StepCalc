using System;
using StepCalc.Protocol.Commands;
using StepCalc.Protocol.Models;
using StepCalc.Protocol.Utilities;
using Xunit;

namespace StepCalc.Protocol.Tests.Tests;

public sealed class WalkingPadCommandTests
{
    [Fact]
    public void CreateStatusRequest_ReturnsExpectedBytes()
    {
        var command = WalkingPadCommands.CreateStatusRequest();

        Assert.Equal("F7 A2 00 00 A2 FD", HexUtils.ToHex(command));
    }

    [Fact]
    public void CreateStartCommand_ReturnsExpectedBytes()
    {
        var command = WalkingPadCommands.CreateStartCommand();

        Assert.Equal("F7 A2 04 01 A7 FD", HexUtils.ToHex(command));
    }

    [Fact]
    public void CreateStopCommand_ReturnsSpeedZeroBytes()
    {
        var command = WalkingPadCommands.CreateStopCommand();

        Assert.Equal("F7 A2 01 00 A3 FD", HexUtils.ToHex(command));
    }

    [Theory]
    [InlineData(1.0, "F7 A2 01 0A AD FD")]
    [InlineData(2.5, "F7 A2 01 19 BC FD")]
    [InlineData(3.0, "F7 A2 01 1E C1 FD")]
    public void CreateSetSpeedCommand_ReturnsExpectedBytes(
        decimal speedKmh,
        string expectedHex)
    {
        var command = WalkingPadCommands.CreateSetSpeedCommand(speedKmh);

        Assert.Equal(expectedHex, HexUtils.ToHex(command));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(6.1)]
    public void CreateSetSpeedCommand_WhenSpeedIsOutOfRange_Throws(decimal speedKmh)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => WalkingPadCommands.CreateSetSpeedCommand(speedKmh));
    }

    [Theory]
    [InlineData(WalkingPadMode.Auto, "F7 A2 02 00 A4 FD")]
    [InlineData(WalkingPadMode.Manual, "F7 A2 02 01 A5 FD")]
    [InlineData(WalkingPadMode.Standby, "F7 A2 02 02 A6 FD")]
    public void CreateSetModeCommand_ReturnsExpectedBytes(
        WalkingPadMode mode,
        string expectedHex)
    {
        var command = WalkingPadCommands.CreateSetModeCommand(mode);

        Assert.Equal(expectedHex, HexUtils.ToHex(command));
    }

    [Fact]
    public void CreateFtmsRequestControlCommand_ReturnsExpectedBytes()
    {
        var command = WalkingPadCommands.CreateFtmsRequestControlCommand();

        Assert.Equal("00", HexUtils.ToHex(command));
    }

    [Fact]
    public void CreateFtmsStartOrResumeCommand_ReturnsExpectedBytes()
    {
        var command = WalkingPadCommands.CreateFtmsStartOrResumeCommand();

        Assert.Equal("07", HexUtils.ToHex(command));
    }

    [Fact]
    public void CreateFtmsStopCommand_ReturnsExpectedBytes()
    {
        var command = WalkingPadCommands.CreateFtmsStopCommand();

        Assert.Equal("08 01", HexUtils.ToHex(command));
    }

    [Theory]
    [InlineData(1.0, "02 64 00")]
    [InlineData(2.5, "02 FA 00")]
    [InlineData(3.0, "02 2C 01")]
    public void CreateFtmsSetTargetSpeedCommand_ReturnsExpectedBytes(
        decimal speedKmh,
        string expectedHex)
    {
        var command = WalkingPadCommands.CreateFtmsSetTargetSpeedCommand(speedKmh);

        Assert.Equal(expectedHex, HexUtils.ToHex(command));
    }
}
