using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using RcCarSimulator.Core;

namespace RcCarSimulator.ConsoleApp;

public static class InputParser
{
    public static bool TryParseRoom(
        string? input,
        [NotNullWhen(true)] out Room? room,
        out string error)
    {
        room = null;
        error = string.Empty;

        string[] parts = SplitInput(input);

        if (parts.Length != 2)
        {
            error = "Enter two integers separated by a space.";
            return false;
        }

        if (!TryParseInteger(parts[0], out int width)
            || !TryParseInteger(parts[1], out int height))
        {
            error = "Room dimensions must be valid integers.";
            return false;
        }

        if (width <= 0 || height <= 0)
        {
            error = "Room dimensions must be greater than zero.";
            return false;
        }

        room = new Room(width, height);
        return true;
    }

    public static bool TryParseStartingState(
        string? input,
        Room room,
        [NotNullWhen(true)] out MonsterTruck? truck,
        out string error)
    {
        ArgumentNullException.ThrowIfNull(room);

        truck = null;
        error = string.Empty;

        string[] parts = SplitInput(input);

        if (parts.Length != 3)
        {
            error = "Enter two integers and a heading (x y N/E/S/W).";
            return false;
        }

        if (!TryParseInteger(parts[0], out int x)
            || !TryParseInteger(parts[1], out int y))
        {
            error = "Starting coordinates must be valid integers.";
            return false;
        }

        if (!TryParseDirection(parts[2], out Direction heading))
        {
            error = "Heading must be N, E, S or W.";
            return false;
        }

        var position = new Position(x, y);

        if (!room.Contains(position))
        {
            error = "Starting position must be inside the room.";
            return false;
        }

        truck = new MonsterTruck(position, heading);
        return true;
    }

    public static bool TryParseCommands(
        string? input,
        out Command[] commands,
        out string error)
    {
        commands = Array.Empty<Command>();
        error = string.Empty;

        if (input is null)
        {
            error = "Command input is missing.";
            return false;
        }

        string sequence = input.Trim();
        var parsedCommands = new Command[sequence.Length];

        for (int i = 0; i < sequence.Length; i++)
        {
            Command? command = sequence[i] switch
            {
                'F' or 'f' => Command.Forward,
                'B' or 'b' => Command.Backward,
                'L' or 'l' => Command.Left,
                'R' or 'r' => Command.Right,
                _ => null
            };

            if (command is null)
            {
                error = $"Invalid command '{sequence[i]}' at position {i + 1}. "
                    + "Use F, B, L or R.";

                return false;
            }

            parsedCommands[i] = command.Value;
        }

        commands = parsedCommands;
        return true;
    }

    private static bool TryParseDirection(
        string input,
        out Direction direction)
    {
        Direction? parsedDirection = input switch
        {
            "N" or "n" => Direction.North,
            "E" or "e" => Direction.East,
            "S" or "s" => Direction.South,
            "W" or "w" => Direction.West,
            _ => null
        };

        if (parsedDirection is null)
        {
            direction = default;
            return false;
        }

        direction = parsedDirection.Value;
        return true;
    }

    private static bool TryParseInteger(
        string input,
        out int value)
    {
        return int.TryParse(
            input,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out value);
    }

    private static string[] SplitInput(string? input)
    {
        return input?.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries)
            ?? Array.Empty<string>();
    }
}
