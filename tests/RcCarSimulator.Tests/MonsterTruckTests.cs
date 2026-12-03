using RcCarSimulator.Core;
using Xunit;

namespace RcCarSimulator.Tests;

public class MonsterTruckTests
{
    [Theory]
    [InlineData(Direction.North, Command.Forward, 3, 4)]
    [InlineData(Direction.East, Command.Forward, 4, 3)]
    [InlineData(Direction.South, Command.Forward, 3, 2)]
    [InlineData(Direction.West, Command.Forward, 2, 3)]
    [InlineData(Direction.North, Command.Backward, 3, 2)]
    [InlineData(Direction.East, Command.Backward, 2, 3)]
    [InlineData(Direction.South, Command.Backward, 3, 4)]
    [InlineData(Direction.West, Command.Backward, 4, 3)]
    public void Execute_WithMovementCommand_ChangesPosition(
        Direction heading,
        Command command,
        int expectedX,
        int expectedY)
    {
        // Arrange
        var truck = new MonsterTruck(
            new Position(3, 3), heading);

        // Act
        MonsterTruck result = truck.Execute(command);

        // Assert
        Assert.Equal(
            new Position(expectedX, expectedY),
            result.Position);

        Assert.Equal(heading, result.Heading);
    }

    [Theory]
    [InlineData(Direction.North, Command.Left, Direction.West)]
    [InlineData(Direction.West, Command.Left, Direction.South)]
    [InlineData(Direction.South, Command.Left, Direction.East)]
    [InlineData(Direction.East, Command.Left, Direction.North)]
    [InlineData(Direction.North, Command.Right, Direction.East)]
    [InlineData(Direction.East, Command.Right, Direction.South)]
    [InlineData(Direction.South, Command.Right, Direction.West)]
    [InlineData(Direction.West, Command.Right, Direction.North)]
    public void Execute_WithRotationCommand_ChangesHeading(
        Direction heading,
        Command command,
        Direction expectedHeading)
    {
        // Arrange
        var startPosition = new Position(3, 3);
        var truck = new MonsterTruck(startPosition, heading);

        // Act
        MonsterTruck result = truck.Execute(command);

        // Assert
        Assert.Equal(expectedHeading, result.Heading);
        Assert.Equal(startPosition, result.Position);
    }

    [Fact]
    public void Execute_DoesNotModifyOriginalTruck()
    {
        // Arrange
        var truck = new MonsterTruck(
            new Position(2, 3), Direction.North);

        // Act
        MonsterTruck moved = truck.Execute(Command.Forward);
        MonsterTruck rotated = moved.Execute(Command.Right);

        // Assert
        Assert.Equal(new Position(2, 3), truck.Position);
        Assert.Equal(Direction.North, truck.Heading);

        Assert.Equal(new Position(2, 4), moved.Position);
        Assert.Equal(Direction.North, moved.Heading);

        Assert.Equal(new Position(2, 4), rotated.Position);
        Assert.Equal(Direction.East, rotated.Heading);

        Assert.NotSame(truck, moved);
        Assert.NotSame(moved, rotated);
    }

    [Fact]
    public void Constructor_WithInvalidHeading_ThrowsException()
    {
        // Act
        var exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new MonsterTruck(
                    new Position(0, 0), (Direction)99));

        // Assert
        Assert.Equal("heading", exception.ParamName);
    }

    [Fact]
    public void Execute_WithInvalidCommand_ThrowsException()
    {
        // Arrange
        var truck = new MonsterTruck(
            new Position(0, 0), Direction.North);

        // Act
        var exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => truck.Execute((Command)99));

        // Assert
        Assert.Equal("command", exception.ParamName);
    }

    [Theory]
    [InlineData(int.MaxValue, Direction.East)]
    [InlineData(int.MinValue, Direction.West)]
    public void Execute_WhenCoordinateOverflows_ThrowsException(
        int x, Direction heading)
    {
        // Arrange
        var truck = new MonsterTruck(
            new Position(x, 0), heading);

        // Act and Assert
        Assert.Throws<OverflowException>(
            () => truck.Execute(Command.Forward));
    }
}
