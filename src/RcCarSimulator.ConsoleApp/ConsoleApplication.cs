using RcCarSimulator.Core;

namespace RcCarSimulator.ConsoleApp;

public sealed class ConsoleApplication
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleApplication(
        TextReader input,
        TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        _input = input;
        _output = output;
    }

    public int Run()
    {
        _output.WriteLine("RC Car Simulator");
        _output.WriteLine("------------------------------");

        Room? room;

        while (true)
        {
            _output.WriteLine(
                "Enter room dimensions (width height):");

            string? input = _input.ReadLine();

            if (input is null)
            {
                return HandleEndOfInput();
            }

            if (InputParser.TryParseRoom(
                input, out room, out string error))
            {
                break;
            }

            _output.WriteLine($"Error: {error}");
        }

        MonsterTruck? truck;

        while (true)
        {
            _output.WriteLine(
                "Enter starting position and heading (x y N/E/S/W):");

            string? input = _input.ReadLine();

            if (input is null)
            {
                return HandleEndOfInput();
            }

            if (InputParser.TryParseStartingState(
                input, room, out truck, out string error))
            {
                break;
            }

            _output.WriteLine($"Error: {error}");
        }

        Command[] commands;

        while (true)
        {
            _output.WriteLine(
                "Enter commands (F, B, L, R):");

            string? input = _input.ReadLine();

            if (input is null)
            {
                return HandleEndOfInput();
            }

            if (InputParser.TryParseCommands(
                input, out commands, out string error))
            {
                break;
            }

            _output.WriteLine($"Error: {error}");
        }

        var simulator = new Simulator();

        SimulationResult result =
            simulator.Run(room, truck, commands);

        _output.WriteLine();

        if (result.Collision is Collision collision)
        {
            WriteCollisionResult(result, collision);
            return 1;
        }

        WriteSuccessfulResult(result);
        return 0;
    }

    private void WriteSuccessfulResult(SimulationResult result)
    {
        _output.WriteLine("Simulation successful.");

        _output.WriteLine(
            $"Final position: {FormatPosition(result.FinalPosition)}");

        _output.WriteLine(
            $"Final heading: {FormatHeading(result.FinalHeading)}");
    }

    private void WriteCollisionResult(
        SimulationResult result,
        Collision collision)
    {
        _output.WriteLine("Simulation unsuccessful.");

        _output.WriteLine(
            $"Collision at command {collision.StepNumber} "
            + $"({FormatCommand(collision.Command)}): "
            + $"attempted position {FormatPosition(collision.AttemptedPosition)} "
            + "is outside the room.");

        _output.WriteLine(
            $"Last valid position: {FormatPosition(result.FinalPosition)}");

        _output.WriteLine(
            $"Last valid heading: {FormatHeading(result.FinalHeading)}");
    }

    private int HandleEndOfInput()
    {
        _output.WriteLine(
            "Input ended before the simulation could start.");

        return 2;
    }

    private static string FormatPosition(Position position)
    {
        return FormattableString.Invariant(
            $"({position.X}, {position.Y})");
    }

    private static string FormatHeading(Direction heading)
    {
        return heading switch
        {
            Direction.North => "N",
            Direction.East => "E",
            Direction.South => "S",
            Direction.West => "W",
            _ => throw new ArgumentOutOfRangeException(nameof(heading))
        };
    }

    private static string FormatCommand(Command command)
    {
        return command switch
        {
            Command.Forward => "F",
            Command.Backward => "B",
            Command.Left => "L",
            Command.Right => "R",
            _ => throw new ArgumentOutOfRangeException(nameof(command))
        };
    }
}
