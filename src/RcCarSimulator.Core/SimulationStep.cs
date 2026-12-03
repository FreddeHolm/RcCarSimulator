namespace RcCarSimulator.Core;

// State after a command attempt; on collision, Truck is the last valid state.
public sealed record SimulationStep(
    int StepNumber,
    Command Command,
    MonsterTruck Truck,
    Collision? Collision);
