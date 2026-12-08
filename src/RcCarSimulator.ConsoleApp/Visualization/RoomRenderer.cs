using System.Text;
using RcCarSimulator.Core;

namespace RcCarSimulator.ConsoleApp.Visualization;

public static class RoomRenderer
{
    public static string Render(Room room, MonsterTruck start,
        IReadOnlyList<Command> commands, IReadOnlyList<SimulationStep> steps,
        int attempted)
    {
        // This renderer is only intended for bounded visual-mode inputs.
        if (VisualPolicy.GetFallbackReason(room, commands.Count, 0) is not null)
            throw new ArgumentOutOfRangeException(nameof(room), "Visual limits exceeded.");
        if (attempted < 0 || attempted > steps.Count)
            throw new ArgumentOutOfRangeException(nameof(attempted));

        SimulationStep? current = attempted == 0 ? null : steps[attempted - 1];
        MonsterTruck truck = current?.Truck ?? start;
        Collision? collision = current?.Collision;
        int completed = attempted - (collision is null ? 0 : 1);
        int moves = steps.Take(completed).Count(s => s.Command is Command.Forward or Command.Backward);
        int turns = completed - moves;
        var visited = steps.Take(completed).Select(s => s.Truck.Position).ToHashSet();
        visited.Add(start.Position);

        var text = new StringBuilder();
        void Line(string value = "") => text.Append(value).Append('\n');

        Line("RC CAR SIMULATOR | MONSTER TRUCK | VISUAL MODE");
        Line($"Room: {room.Width} x {room.Height} m | North is up");
        Line($"Position: {PositionText(truck.Position)} | Heading: {truck.Heading}");
        Line();
        string border = "   +" + new string('-', room.Width * 3) + "+";
        Line(border);
        for (int y = room.Height - 1; y >= 0; y--)
        {
            text.Append($"{y,2} |");
            for (int x = 0; x < room.Width; x++)
            {
                var position = new Position(x, y);
                string cell = position == truck.Position
                    ? collision is null ? Arrow(truck.Heading).ToString() : "X"
                    : visited.Contains(position) ? "*" : ".";
                text.Append(' ').Append(cell).Append(' ');
            }
            Line("|");
        }
        Line(border);
        text.Append("    ");
        for (int x = 0; x < room.Width; x++) text.Append($"{x,2} ");
        Line();
        Line("^ > v < = truck | * = visited | X = collision");
        Line();
        Line(current is null ? "Current: start" :
            $"Current: #{attempted} ({CommandLetter(current.Command)})");
        Line("Queue: " + Queue(commands, attempted));
        int filled = commands.Count == 0 ? 20 : 20 * attempted / commands.Count;
        Line($"Progress: [{new string('#', filled)}{new string('-', 20 - filled)}] {attempted}/{commands.Count}");
        Line($"Completed: {completed} | Moves: {moves} | Turns: {turns}");
        Line($"Remaining: {commands.Count - attempted} | Distance: {moves} m");
        if (collision is not null)
        {
            Line($"COLLISION: {Wall(room, collision.AttemptedPosition)} wall at {PositionText(collision.AttemptedPosition)}");
            Line($"Stopped. {commands.Count - attempted} command(s) skipped.");
        }
        else if (attempted == commands.Count)
        {
            Line("SUCCESS: all commands completed.");
            Line("Ready for the final result.");
        }
        else
        {
            Line("Simulation in progress...");
            Line(" ");
        }
        return text.ToString().TrimEnd('\n');
    }

    private static string Queue(IReadOnlyList<Command> commands, int attempted)
    {
        if (commands.Count == 0) return "(empty)";
        int first = Math.Max(0, attempted - 4);
        int end = Math.Min(commands.Count, first + 9);
        var tokens = new List<string>();
        if (first > 0) tokens.Add("...");
        for (int i = first; i < end; i++)
        {
            char letter = CommandLetter(commands[i]);
            tokens.Add(i == attempted - 1 ? $"[{letter}]" : letter.ToString());
        }
        if (end < commands.Count) tokens.Add("...");
        return string.Join(" ", tokens);
    }

    private static char Arrow(Direction heading) => heading switch
    {
        Direction.North => '^', Direction.East => '>',
        Direction.South => 'v', Direction.West => '<',
        _ => throw new ArgumentOutOfRangeException(nameof(heading))
    };

    private static char CommandLetter(Command command) => command switch
    {
        Command.Forward => 'F', Command.Backward => 'B',
        Command.Left => 'L', Command.Right => 'R',
        _ => throw new ArgumentOutOfRangeException(nameof(command))
    };

    private static string PositionText(Position p) => FormattableString.Invariant($"({p.X}, {p.Y})");

    private static string Wall(Room room, Position p) => p.X < 0 ? "West"
        : p.X >= room.Width ? "East" : p.Y < 0 ? "South" : "North";
}
