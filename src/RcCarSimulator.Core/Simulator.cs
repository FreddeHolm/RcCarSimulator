namespace RcCarSimulator.Core;

public sealed class Simulator
{
    public SimulationResult Run(
        Room room,
        MonsterTruck truck,
        IEnumerable<Command> commands)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(truck);
        ArgumentNullException.ThrowIfNull(commands);

        if (!room.Contains(truck.Position))
        {
            throw new ArgumentException(
                "The truck's starting position must be inside the room.",
                nameof(truck));
        }

        MonsterTruck currentTruck = truck;
        int stepNumber = 0;

        foreach (Command command in commands)
        {
            stepNumber = checked(stepNumber + 1);

            MonsterTruck nextTruck =
                currentTruck.Execute(command);

            if (!room.Contains(nextTruck.Position))
            {
                var collision = new Collision(
                    stepNumber,
                    command,
                    nextTruck.Position);

                return new SimulationResult(
                    currentTruck.Position,
                    currentTruck.Heading,
                    collision);
            }

            currentTruck = nextTruck;
        }

        return new SimulationResult(
            currentTruck.Position,
            currentTruck.Heading);
    }
}
