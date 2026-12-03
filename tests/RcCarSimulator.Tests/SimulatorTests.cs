using RcCarSimulator.Core;
using Xunit;

namespace RcCarSimulator.Tests;

public class SimulatorTests
{
    [Fact]
    public void Run_WithValidCommands_ReturnsExpectedFinalState()
    {
        // Arrange
        var room = new Room(8, 6);
        var truck = new MonsterTruck(
            new Position(2, 1), Direction.North);

        Command[] commands =
        {
            Command.Forward,
            Command.Forward,
            Command.Right,
            Command.Forward,
            Command.Forward,
            Command.Left,
            Command.Backward,
            Command.Backward
        };

        var simulator = new Simulator();

        // Act
        SimulationResult result =
            simulator.Run(room, truck, commands);

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Null(result.Collision);
        Assert.Equal(new Position(4, 1), result.FinalPosition);
        Assert.Equal(Direction.North, result.FinalHeading);
    }

    [Theory]
    [InlineData(1, 3, Direction.North, Command.Forward, 1, 4)]
    [InlineData(1, 3, Direction.South, Command.Backward, 1, 4)]
    [InlineData(3, 1, Direction.East, Command.Forward, 4, 1)]
    [InlineData(3, 1, Direction.West, Command.Backward, 4, 1)]
    [InlineData(1, 0, Direction.South, Command.Forward, 1, -1)]
    [InlineData(1, 0, Direction.North, Command.Backward, 1, -1)]
    [InlineData(0, 1, Direction.West, Command.Forward, -1, 1)]
    [InlineData(0, 1, Direction.East, Command.Backward, -1, 1)]
    public void Run_WhenTruckHitsWall_ReturnsCollision(
        int startX,
        int startY,
        Direction heading,
        Command command,
        int attemptedX,
        int attemptedY)
    {
        // Arrange
        var room = new Room(4, 4);
        var startPosition = new Position(startX, startY);
        var truck = new MonsterTruck(startPosition, heading);
        var simulator = new Simulator();

        // Act
        SimulationResult result =
            simulator.Run(room, truck, new[] { command });

        // Assert
        Assert.False(result.IsSuccessful);
        Assert.Equal(startPosition, result.FinalPosition);
        Assert.Equal(heading, result.FinalHeading);

        Collision collision =
            Assert.IsType<Collision>(result.Collision);

        Assert.Equal(1, collision.StepNumber);
        Assert.Equal(command, collision.Command);

        Assert.Equal(
            new Position(attemptedX, attemptedY),
            collision.AttemptedPosition);
    }

    [Fact]
    public void Run_WithAssignmentSample_CollidesAtThirdCommand()
    {
        // Arrange
        var room = new Room(8, 6);
        var truck = new MonsterTruck(
            new Position(2, 3), Direction.North);

        Command[] commands =
        {
            Command.Forward,
            Command.Forward,
            Command.Forward,
            Command.Right,
            Command.Forward,
            Command.Forward,
            Command.Left,
            Command.Backward,
            Command.Backward
        };

        var simulator = new Simulator();

        // Act
        SimulationResult result =
            simulator.Run(room, truck, commands);

        // Assert
        Assert.False(result.IsSuccessful);
        Assert.Equal(new Position(2, 5), result.FinalPosition);
        Assert.Equal(Direction.North, result.FinalHeading);

        Collision collision =
            Assert.IsType<Collision>(result.Collision);

        Assert.Equal(3, collision.StepNumber);
        Assert.Equal(Command.Forward, collision.Command);

        Assert.Equal(
            new Position(2, 6),
            collision.AttemptedPosition);
    }

    [Fact]
    public void Run_WithEmptyCommands_ReturnsStartingState()
    {
        // Arrange
        var room = new Room(4, 4);
        var truck = new MonsterTruck(
            new Position(2, 1), Direction.West);

        var simulator = new Simulator();

        // Act
        SimulationResult result = simulator.Run(
            room, truck, Array.Empty<Command>());

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Null(result.Collision);
        Assert.Equal(truck.Position, result.FinalPosition);
        Assert.Equal(truck.Heading, result.FinalHeading);
    }

    [Fact]
    public void Run_WithRotationsInOneByOneRoom_Succeeds()
    {
        // Arrange
        var room = new Room(1, 1);
        var truck = new MonsterTruck(
            new Position(0, 0), Direction.North);

        Command[] commands =
        {
            Command.Left,
            Command.Right,
            Command.Right
        };

        var simulator = new Simulator();

        // Act
        SimulationResult result =
            simulator.Run(room, truck, commands);

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Equal(new Position(0, 0), result.FinalPosition);
        Assert.Equal(Direction.East, result.FinalHeading);
        Assert.Null(result.Collision);
    }

    [Fact]
    public void Run_AfterCollision_DoesNotReadRemainingCommands()
    {
        // Arrange
        var room = new Room(1, 1);
        var truck = new MonsterTruck(
            new Position(0, 0), Direction.North);

        var simulator = new Simulator();

        static IEnumerable<Command> Commands()
        {
            yield return Command.Forward;

            throw new InvalidOperationException(
                "Commands after a collision must not be read.");
        }

        // Act
        SimulationResult result =
            simulator.Run(room, truck, Commands());

        // Assert
        Assert.False(result.IsSuccessful);

        Collision collision =
            Assert.IsType<Collision>(result.Collision);

        Assert.Equal(1, collision.StepNumber);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(4, 0)]
    [InlineData(0, 4)]
    public void Run_WithInvalidStartingPosition_ThrowsException(
        int x, int y)
    {
        // Arrange
        var room = new Room(4, 4);
        var truck = new MonsterTruck(
            new Position(x, y), Direction.North);

        var simulator = new Simulator();

        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => simulator.Run(
                room, truck, Array.Empty<Command>()));

        // Assert
        Assert.Equal("truck", exception.ParamName);
    }

    [Fact]
    public void Run_WithNullRoom_ThrowsException()
    {
        var simulator = new Simulator();
        var truck = new MonsterTruck(
            new Position(0, 0), Direction.North);

        var exception = Assert.Throws<ArgumentNullException>(
            () => simulator.Run(
                null!, truck, Array.Empty<Command>()));

        Assert.Equal("room", exception.ParamName);
    }

    [Fact]
    public void Run_WithNullTruck_ThrowsException()
    {
        var simulator = new Simulator();
        var room = new Room(4, 4);

        var exception = Assert.Throws<ArgumentNullException>(
            () => simulator.Run(
                room, null!, Array.Empty<Command>()));

        Assert.Equal("truck", exception.ParamName);
    }

    [Fact]
    public void Run_WithNullCommands_ThrowsException()
    {
        var simulator = new Simulator();
        var room = new Room(4, 4);
        var truck = new MonsterTruck(
            new Position(0, 0), Direction.North);

        var exception = Assert.Throws<ArgumentNullException>(
            () => simulator.Run(room, truck, null!));

        Assert.Equal("commands", exception.ParamName);
    }

    [Theory]
    [InlineData(Direction.East, int.MaxValue, int.MaxValue - 1)]
    [InlineData(Direction.North, int.MaxValue - 1, int.MaxValue)]
    public void Run_WithMaximumRoomDimensions_DetectsCollision(
        Direction heading, int attemptedX, int attemptedY)
    {
        // Arrange
        var room = new Room(int.MaxValue, int.MaxValue);

        var startPosition = new Position(
            int.MaxValue - 1, int.MaxValue - 1);

        var truck = new MonsterTruck(startPosition, heading);
        var simulator = new Simulator();

        // Act
        SimulationResult result = simulator.Run(
            room, truck, new[] { Command.Forward });

        // Assert
        Assert.False(result.IsSuccessful);
        Assert.Equal(startPosition, result.FinalPosition);

        Collision collision =
            Assert.IsType<Collision>(result.Collision);

        Assert.Equal(
            new Position(attemptedX, attemptedY),
            collision.AttemptedPosition);
    }

    [Fact]
    public void Run_MultipleTimes_DoesNotRetainPreviousState()
    {
        // Arrange
        var room = new Room(4, 4);
        var truck = new MonsterTruck(
            new Position(1, 1), Direction.North);

        var simulator = new Simulator();
        Command[] commands = { Command.Forward };

        // Act
        SimulationResult first =
            simulator.Run(room, truck, commands);

        SimulationResult second =
            simulator.Run(room, truck, commands);

        // Assert
        Assert.True(first.IsSuccessful);
        Assert.True(second.IsSuccessful);

        Assert.Equal(new Position(1, 2), first.FinalPosition);
        Assert.Equal(first.FinalPosition, second.FinalPosition);
        Assert.Equal(first.FinalHeading, second.FinalHeading);
        Assert.Equal(new Position(1, 1), truck.Position);
    }

    [Theory]
    [InlineData(Command.Left, Command.Left,
        Command.Left, Command.Left)]
    [InlineData(Command.Right, Command.Right,
        Command.Right, Command.Right)]
    public void Run_WithFourRotations_ReturnsOriginalHeading(
        Command first,
        Command second,
        Command third,
        Command fourth)
    {
        // Arrange
        var room = new Room(4, 4);
        var truck = new MonsterTruck(
            new Position(1, 1), Direction.West);

        var simulator = new Simulator();

        // Act
        SimulationResult result = simulator.Run(
            room, truck,
            new[] { first, second, third, fourth });

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Equal(truck.Position, result.FinalPosition);
        Assert.Equal(truck.Heading, result.FinalHeading);
    }

    [Theory]
    [InlineData(Command.Forward, Command.Backward)]
    [InlineData(Command.Left, Command.Right)]
    public void Run_WithOppositeCommands_ReturnsOriginalState(
        Command first, Command second)
    {
        // Arrange
        var room = new Room(4, 4);
        var truck = new MonsterTruck(
            new Position(1, 1), Direction.North);

        var simulator = new Simulator();

        // Act
        SimulationResult result = simulator.Run(
            room, truck, new[] { first, second });

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Equal(truck.Position, result.FinalPosition);
        Assert.Equal(truck.Heading, result.FinalHeading);
    }
}
