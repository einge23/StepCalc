using StepCalc.Client.Models;

namespace StepCalc.Client.Events;

public sealed class WalkingPadConnectionChangedEventArgs(WalkingPadConnectionState state) : EventArgs
{
    public WalkingPadConnectionState State { get; } = state;
}