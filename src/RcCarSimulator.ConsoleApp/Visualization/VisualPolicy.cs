using RcCarSimulator.Core;

namespace RcCarSimulator.ConsoleApp.Visualization;

public static class VisualPolicy
{
    public const int MaximumWidth = 30;
    public const int MaximumHeight = 20;
    public const int MaximumCommands = 100;
    public const int MaximumDelayBudget = 30_000;

    public const string RoomTooLarge =
        "You might need a cinema screen to visualize this room!";
    public const string SequenceTooLong =
        "Our little truck might run out of fuel before this animation finishes!";
    public const string TerminalTooSmall =
        "This garage is a little too cramped for our truck! Enlarge your terminal to try visual mode next time.";
    public const string TerminalUnavailable =
        "An interactive terminal is not available for visual mode.";

    public static string? GetFallbackReason(Room room, int commandCount, int delayMilliseconds)
    {
        if (room.Width > MaximumWidth || room.Height > MaximumHeight)
            return RoomTooLarge;

        if (commandCount > MaximumCommands
            || (long)commandCount * delayMilliseconds > MaximumDelayBudget)
            return SequenceTooLong;

        return null;
    }

    public static bool Fits(string frame, int width, int height)
    {
        string[] lines = frame.Split('\n');
        // Leave the last column and row free to avoid wrapping/scrolling.
        return lines.Length < height && lines.All(line => line.Length < width);
    }
}
