using StepCalc.Protocol.Commands;
using StepCalc.Protocol.Utilities;

namespace StepCalc.Protocol.Tests.Tests;

public sealed class WalkingPadCommandTests
{
    [Fact]
    public void CreateStatusRequest_ReturnsExpectedBytes()
    {
        var command = WalkingPadCommands.CreateStatusRequest();

        Assert.Equal("F7 A2 00 00 A2 FD", HexUtils.ToHex(command));
    }
}