namespace RcCarSimulator.Core;

public sealed class MonsterTruck
{
    public Position Position { get; }
    public Direction Heading { get; }

    public MonsterTruck(Position position, Direction heading)
    {
        if (!Enum.IsDefined(heading))
        {
            throw new ArgumentOutOfRangeException(
                nameof(heading),
                heading,
                "Invalid heading.");
        }

        Position = position;
        Heading = heading;
    }

    public MonsterTruck Execute(Command command)
    {
        return command switch
        {
            Command.Forward => Move(1),
            Command.Backward => Move(-1),
            Command.Left => new MonsterTruck(
                Position, TurnLeft()),
            Command.Right => new MonsterTruck(
                Position, TurnRight()),

            _ => throw new ArgumentOutOfRangeException(
                nameof(command),
                command,
                "Invalid command.")
        };
    }

    private MonsterTruck Move(int distance)
    {
        Position nextPosition = Heading switch
        {
            Direction.North => new Position(
                Position.X, checked(Position.Y + distance)),

            Direction.East => new Position(
                checked(Position.X + distance), Position.Y),

            Direction.South => new Position(
                Position.X, checked(Position.Y - distance)),

            Direction.West => new Position(
                checked(Position.X - distance), Position.Y),

            _ => throw new InvalidOperationException(
                "Invalid truck heading.")
        };

        return new MonsterTruck(nextPosition, Heading);
    }

    private Direction TurnLeft()
    {
        return Heading switch
        {
            Direction.North => Direction.West,
            Direction.West => Direction.South,
            Direction.South => Direction.East,
            Direction.East => Direction.North,

            _ => throw new InvalidOperationException(
                "Invalid truck heading.")
        };
    }

    private Direction TurnRight()
    {
        return Heading switch
        {
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,

            _ => throw new InvalidOperationException(
                "Invalid truck heading.")
        };
    }
}
