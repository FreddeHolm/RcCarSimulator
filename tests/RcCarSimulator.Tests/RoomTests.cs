using RcCarSimulator.Core;
using Xunit;

namespace RcCarSimulator.Tests;

public class RoomTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(4, 4)]
    [InlineData(8, 6)]
    public void Constructor_WithValidDimensions_SetsProperties(
        int width, int height)
    {
        // Arrange and Act
        var room = new Room(width, height);

        // Assert
        Assert.Equal(width, room.Width);
        Assert.Equal(height, room.Height);
    }

    [Theory]
    [InlineData(0, 4, "width")]
    [InlineData(-1, 4, "width")]
    [InlineData(int.MinValue, 4, "width")]
    [InlineData(4, 0, "height")]
    [InlineData(4, -1, "height")]
    [InlineData(4, int.MinValue, "height")]
    public void Constructor_WithInvalidDimensions_ThrowsException(
        int width, int height, string expectedParameter)
    {
        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Room(width, height));

        // Assert
        Assert.Equal(expectedParameter, exception.ParamName);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(7, 0)]
    [InlineData(0, 5)]
    [InlineData(7, 5)]
    [InlineData(2, 3)]
    public void Contains_WithPositionInsideRoom_ReturnsTrue(
        int x, int y)
    {
        // Arrange
        var room = new Room(8, 6);
        var position = new Position(x, y);

        // Act
        bool result = room.Contains(position);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(8, 0)]
    [InlineData(0, 6)]
    [InlineData(8, 6)]
    [InlineData(int.MaxValue, 0)]
    [InlineData(0, int.MaxValue)]
    public void Contains_WithPositionOutsideRoom_ReturnsFalse(
        int x, int y)
    {
        // Arrange
        var room = new Room(8, 6);
        var position = new Position(x, y);

        // Act
        bool result = room.Contains(position);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Contains_WithOneByOneRoom_OnlyOriginIsValid()
    {
        // Arrange
        var room = new Room(1, 1);

        // Assert
        Assert.True(room.Contains(new Position(0, 0)));

        Assert.False(room.Contains(new Position(1, 0)));
        Assert.False(room.Contains(new Position(0, 1)));
        Assert.False(room.Contains(new Position(-1, 0)));
        Assert.False(room.Contains(new Position(0, -1)));
    }

    [Fact]
    public void Contains_WithMaximumDimensions_HandlesBoundaries()
    {
        // Arrange
        var room = new Room(int.MaxValue, int.MaxValue);

        // Assert
        Assert.True(room.Contains(
            new Position(int.MaxValue - 1, int.MaxValue - 1)));

        Assert.False(room.Contains(
            new Position(int.MaxValue, 0)));

        Assert.False(room.Contains(
            new Position(0, int.MaxValue)));
    }
}
