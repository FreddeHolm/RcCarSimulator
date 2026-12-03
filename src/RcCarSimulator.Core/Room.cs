namespace RcCarSimulator.Core;

public sealed class Room
{
    public int Width { get; }
    public int Height { get; }

    public Room(int width, int height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(width),
                width,
                "Room width must be greater than zero.");
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(height),
                height,
                "Room height must be greater than zero.");
        }

        Width = width;
        Height = height;
    }

    public bool Contains(Position position)
    {
        return position.X >= 0
            && position.X < Width
            && position.Y >= 0
            && position.Y < Height;
    }
}
