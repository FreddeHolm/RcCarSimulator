using RcCarSimulator.Core;

namespace RcCarSimulator.ConsoleApp;

public sealed class ConsoleApplication
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly Func<Room, MonsterTruck, Command[], SimulationResult> _runSimulation;

    public ConsoleApplication(
        TextReader input,
        TextWriter output,
        Func<Room, MonsterTruck, Command[], SimulationResult>? runSimulation = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        _input = input;
        _output = output;
        _runSimulation = runSimulation ?? ((room, truck, commands) =>
            new Simulator().Run(room, truck, commands));
    }

    public int Run()
    {
        _output.WriteLine("============================================================");
        _output.WriteLine("Welcome to HiQ's World-Class RC Car Simulator!");
        _output.WriteLine("============================================================");
        _output.WriteLine("Simulate driving a radio-controlled Monster Truck inside a room.");
        _output.WriteLine("To start the simulation, provide the following three inputs.");
        _output.WriteLine();

        Room? room;
        while (true)
        {
            _output.WriteLine("STEP 1 OF 3 - Room dimensions");
            _output.WriteLine("Enter two positive whole numbers in meters, separated by a space.");
            _output.WriteLine("Example: 8 6 (width 8 m, height 6 m)");
            _output.WriteLine("Enter room dimensions (width height):");
            string? input = _input.ReadLine();
            if (input is null) return HandleEndOfInput();
            if (InputParser.TryParseRoom(input, out room, out string error)) break;
            _output.WriteLine($"Error: {error}");
        }

        _output.WriteLine();
        MonsterTruck? truck;
        while (true)
        {
            _output.WriteLine("STEP 2 OF 3 - Starting position and heading");
            _output.WriteLine("Enter two whole-number coordinates and one compass direction.");
            _output.WriteLine("The bottom-left corner is (0, 0). North increases Y; east increases X.");
            _output.WriteLine(FormattableString.Invariant(
                $"Valid coordinates: X = 0 to {room.Width - 1}, Y = 0 to {room.Height - 1}."));
            _output.WriteLine("N = North, E = East, S = South, W = West");
            _output.WriteLine("Example: 0 0 N");
            _output.WriteLine("Enter starting position and heading (x y N/E/S/W):");
            string? input = _input.ReadLine();
            if (input is null) return HandleEndOfInput();
            if (InputParser.TryParseStartingState(input, room, out truck, out string error)) break;
            _output.WriteLine($"Error: {error}");
        }

        _output.WriteLine();
        Command[] commands;
        while (true)
        {
            _output.WriteLine("STEP 3 OF 3 - Driving commands");
            _output.WriteLine("F = Forward 1 meter   | B = Backward 1 meter");
            _output.WriteLine("L = Turn left 90 deg  | R = Turn right 90 deg");
            _output.WriteLine("Turning changes the heading without moving the truck.");
            _output.WriteLine("Enter commands without spaces, e.g. FFRFFLBB.");
            _output.WriteLine("Uppercase and lowercase are accepted. An empty line means no movement.");
            _output.WriteLine("Enter commands (F, B, L, R):");
            string? input = _input.ReadLine();
            if (input is null) return HandleEndOfInput();
            if (InputParser.TryParseCommands(input, out commands, out string error)) break;
            _output.WriteLine($"Error: {error}");
        }

        _output.WriteLine();
        _output.WriteLine("Starting simulation...");
        SimulationResult result = _runSimulation(room, truck, commands);
        _output.WriteLine();
        _output.WriteLine("============================================================");
        _output.WriteLine("SIMULATION RESULT");
        _output.WriteLine("============================================================");
        if (result.Collision is Collision collision)
        {
            _output.WriteLine("Status: COLLISION");
            WriteCollisionResult(result, collision);
            _output.WriteLine(FormattableString.Invariant(
                $"Commands completed: {collision.StepNumber - 1}/{commands.Length}"));
            _output.WriteLine(FormattableString.Invariant(
                $"Commands skipped: {commands.Length - collision.StepNumber}"));
            _output.WriteLine("============================================================");
            return 1;
        }

        _output.WriteLine("Status: SUCCESS");
        WriteSuccessfulResult(result);
        _output.WriteLine(FormattableString.Invariant(
            $"Commands completed: {commands.Length}/{commands.Length}"));
        _output.WriteLine("============================================================");
        return 0;
    }

    private void WriteSuccessfulResult(SimulationResult result)
    {
        _output.WriteLine("Simulation successful.");
        _output.WriteLine($"Final position: {FormatPosition(result.FinalPosition)}");
        _output.WriteLine($"Final heading: {FormatHeading(result.FinalHeading)}");
    }

    private void WriteCollisionResult(SimulationResult result, Collision collision)
    {
        _output.WriteLine("Simulation unsuccessful.");
        _output.WriteLine(
            $"Collision at command {collision.StepNumber} "
            + $"({FormatCommand(collision.Command)}): "
            + $"attempted position {FormatPosition(collision.AttemptedPosition)} "
            + "is outside the room.");
        _output.WriteLine($"Last valid position: {FormatPosition(result.FinalPosition)}");
        _output.WriteLine($"Last valid heading: {FormatHeading(result.FinalHeading)}");
    }

    private int HandleEndOfInput()
    {
        _output.WriteLine("Input ended before the simulation could start.");
        return 2;
    }

    private static string FormatPosition(Position position) =>
        FormattableString.Invariant($"({position.X}, {position.Y})");

    private static string FormatHeading(Direction heading) => heading switch
    {
        Direction.North => "N",
        Direction.East => "E",
        Direction.South => "S",
        Direction.West => "W",
        _ => throw new ArgumentOutOfRangeException(nameof(heading))
    };

    private static string FormatCommand(Command command) => command switch
    {
        Command.Forward => "F",
        Command.Backward => "B",
        Command.Left => "L",
        Command.Right => "R",
        _ => throw new ArgumentOutOfRangeException(nameof(command))
    };
}
