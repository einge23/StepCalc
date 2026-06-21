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
}