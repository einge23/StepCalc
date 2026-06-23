using StepCalc.Protocol.Models;

namespace StepCalc.Client.Events;

public sealed class WalkingPadStatusChangedEventArgs(WalkingPadStatus status) : EventArgs
{
    public WalkingPadStatus Status { get; } = status;
}