namespace RcCarSimulator.Core;

public sealed class SimulationResult
{
    public bool IsSuccessful => Collision is null;

    public Position FinalPosition { get; }
    public Direction FinalHeading { get; }

    public Collision? Collision { get; }

    internal SimulationResult(
        Position finalPosition,
        Direction finalHeading,
        Collision? collision = null)
    {
        FinalPosition = finalPosition;
        FinalHeading = finalHeading;
        Collision = collision;
    }
}
