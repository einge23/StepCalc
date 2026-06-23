namespace StepCalc.Client.Constants;

public static class WalkingPadBleUuids
{
    public static readonly Guid FitnessMachineService =
        Guid.Parse("00001826-0000-1000-8000-00805f9b34fb");

    public static readonly Guid TreadmillData =
        Guid.Parse("00002acd-0000-1000-8000-00805f9b34fb");

    public static readonly Guid TrainingStatus =
        Guid.Parse("00002ad3-0000-1000-8000-00805f9b34fb");

    public static readonly Guid FitnessMachineStatus =
        Guid.Parse("00002ada-0000-1000-8000-00805f9b34fb");

    public static readonly Guid FitnessMachineControlPoint =
        Guid.Parse("00002ad9-0000-1000-8000-00805f9b34fb");

    public static readonly Guid WalkingPadNotify =
        Guid.Parse("0000ffc1-0000-1000-8000-00805f9b34fb");

    public static readonly Guid WalkingPadWrite =
        Guid.Parse("0000ffc2-0000-1000-8000-00805f9b34fb");
}
