using RcCarSimulator.ConsoleApp;
using RcCarSimulator.Core;
using Xunit;

namespace RcCarSimulator.Tests;

public class InputParserTests
{
    [Theory]
    [InlineData("8 6", 8, 6)]
    [InlineData("1 1", 1, 1)]
    [InlineData("  8 \t 6  ", 8, 6)]
    [InlineData("2147483647 2147483647",
        int.MaxValue, int.MaxValue)]
    public void TryParseRoom_WithValidInput_ReturnsRoom(
        string input,
        int expectedWidth,
        int expectedHeight)
    {
        // Act
        bool success = InputParser.TryParseRoom(
            input, out Room? room, out string error);

        // Assert
        Assert.True(success);
        Assert.Empty(error);

        Room parsedRoom = Assert.IsType<Room>(room);

        Assert.Equal(expectedWidth, parsedRoom.Width);
        Assert.Equal(expectedHeight, parsedRoom.Height);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("8")]
    [InlineData("8 6 4")]
    [InlineData("0 6")]
    [InlineData("-8 6")]
    [InlineData("8 0")]
    [InlineData("8 -6")]
    [InlineData("8.5 6")]
    [InlineData("hello 6")]
    [InlineData("2147483648 6")]
    public void TryParseRoom_WithInvalidInput_ReturnsFalse(
        string? input)
    {
        // Act
        bool success = InputParser.TryParseRoom(
            input, out Room? room, out string error);

        // Assert
        Assert.False(success);
        Assert.Null(room);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Theory]
    [InlineData("2 3 N", 2, 3, Direction.North)]
    [InlineData("0 0 E", 0, 0, Direction.East)]
    [InlineData("7 5 S", 7, 5, Direction.South)]
    [InlineData("7 0 W", 7, 0, Direction.West)]
    [InlineData("2 3 n", 2, 3, Direction.North)]
    [InlineData("  2 \t 3  w  ", 2, 3, Direction.West)]
    public void TryParseStartingState_WithValidInput_ReturnsTruck(
        string input,
        int expectedX,
        int expectedY,
        Direction expectedHeading)
    {
        // Arrange
        var room = new Room(8, 6);

        // Act
        bool success = InputParser.TryParseStartingState(
            input, room, out MonsterTruck? truck,
            out string error);

        // Assert
        Assert.True(success);
        Assert.Empty(error);

        MonsterTruck parsedTruck =
            Assert.IsType<MonsterTruck>(truck);

        Assert.Equal(
            new Position(expectedX, expectedY),
            parsedTruck.Position);

        Assert.Equal(expectedHeading, parsedTruck.Heading);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2 3")]
    [InlineData("2 3 N X")]
    [InlineData("-1 0 W")]
    [InlineData("8 0 N")]
    [InlineData("0 6 S")]
    [InlineData("0 -1 E")]
    [InlineData("2.5 3 N")]
    [InlineData("2 2147483648 N")]
    [InlineData("2 3 X")]
    [InlineData("2 3 North")]
    [InlineData("2 3 0")]
    public void TryParseStartingState_WithInvalidInput_ReturnsFalse(
        string? input)
    {
        // Arrange
        var room = new Room(8, 6);

        // Act
        bool success = InputParser.TryParseStartingState(
            input, room, out MonsterTruck? truck,
            out string error);

        // Assert
        Assert.False(success);
        Assert.Null(truck);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void TryParseStartingState_WithNullRoom_ThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => InputParser.TryParseStartingState(
                "0 0 N", null!, out _, out _));

        Assert.Equal("room", exception.ParamName);
    }

    [Theory]
    [InlineData("FBLR")]
    [InlineData("fblr")]
    [InlineData("  FbLr  ")]
    public void TryParseCommands_WithValidSequence_ReturnsCommands(
        string input)
    {
        // Arrange
        Command[] expected =
        {
            Command.Forward,
            Command.Backward,
            Command.Left,
            Command.Right
        };

        // Act
        bool success = InputParser.TryParseCommands(
            input, out Command[] commands, out string error);

        // Assert
        Assert.True(success);
        Assert.Empty(error);
        Assert.Equal(expected, commands);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void TryParseCommands_WithEmptyInput_ReturnsEmptyArray(
        string input)
    {
        // Act
        bool success = InputParser.TryParseCommands(
            input, out Command[] commands, out string error);

        // Assert
        Assert.True(success);
        Assert.Empty(error);
        Assert.Empty(commands);
    }

    [Theory]
    [InlineData("F", Command.Forward)]
    [InlineData("B", Command.Backward)]
    [InlineData("L", Command.Left)]
    [InlineData("R", Command.Right)]
    public void TryParseCommands_WithSingleCommand_ReturnsCommand(
        string input, Command expectedCommand)
    {
        // Act
        bool success = InputParser.TryParseCommands(
            input, out Command[] commands, out string error);

        // Assert
        Assert.True(success);
        Assert.Empty(error);
        Assert.Equal(expectedCommand, Assert.Single(commands));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("X")]
    [InlineData("FFX")]
    [InlineData("F R")]
    [InlineData("F1")]
    [InlineData("Forward")]
    [InlineData("F\tB")]
    public void TryParseCommands_WithInvalidInput_ReturnsFalse(
        string? input)
    {
        // Act
        bool success = InputParser.TryParseCommands(
            input, out Command[] commands, out string error);

        // Assert
        Assert.False(success);
        Assert.Empty(commands);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void TryParseCommands_WithInvalidCharacter_ReportsPosition()
    {
        // Act
        bool success = InputParser.TryParseCommands(
            "FFXR", out Command[] commands, out string error);

        // Assert
        Assert.False(success);
        Assert.Empty(commands);
        Assert.Contains("'X'", error);
        Assert.Contains("position 3", error);
    }
}
