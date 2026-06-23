

using StepCalc.Protocol.Utilities;
using Xunit;

namespace StepCalc.Protocol.Tests.Tests;

public sealed class HexUtilsTests
{
    [Fact]
    public void ToHex_FormatsBytes()
    {
        var bytes = new byte[] { 0xF7, 0xA2, 0x00, 0xFD };

        var result = HexUtils.ToHex(bytes);

        Assert.Equal("F7 A2 00 FD", result);
    }

    [Fact]
    public void FromHex_ParsesSpacedHex()
    {
        var result = HexUtils.FromHex("F7 A2 00 FD");

        Assert.Equal([0xF7, 0xA2, 0x00, 0xFD], result);
    }
}