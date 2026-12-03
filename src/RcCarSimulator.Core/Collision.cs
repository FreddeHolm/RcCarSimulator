namespace RcCarSimulator.Core;

public sealed record Collision(
    int StepNumber,
    Command Command,
    Position AttemptedPosition);
