namespace StepCalc.Protocol.Constants;

public static class WalkingPadProtocolConstants
{
    public const decimal KmhToMph = 0.621371m;

    public static readonly TimeSpan DefaultStatusPollingInterval =
        TimeSpan.FromSeconds(1);
}