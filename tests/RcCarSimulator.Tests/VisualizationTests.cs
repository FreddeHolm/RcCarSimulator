using RcCarSimulator.ConsoleApp;
using RcCarSimulator.ConsoleApp.Visualization;
using RcCarSimulator.Core;
using Xunit;

namespace RcCarSimulator.Tests;

public class VisualizationTests
{
    [Theory]
    [InlineData(30, 20, 100, 300, null)]
    [InlineData(31, 20, 1, 200, VisualPolicy.RoomTooLarge)]
    [InlineData(30, 21, 1, 200, VisualPolicy.RoomTooLarge)]
    [InlineData(int.MaxValue, int.MaxValue, 0, 0, VisualPolicy.RoomTooLarge)]
    [InlineData(4, 4, 101, 0, VisualPolicy.SequenceTooLong)]
    [InlineData(4, 4, 100, 301, VisualPolicy.SequenceTooLong)]
    [InlineData(4, 4, 30, 1000, null)]
    [InlineData(4, 4, 31, 1000, VisualPolicy.SequenceTooLong)]
    public void Policy_EnforcesVisualLimits(int w, int h, int count, int delay, string? expected)
    {
        Assert.Equal(expected, VisualPolicy.GetFallbackReason(new Room(w, h), count, delay));
    }

    [Theory]
    [InlineData(4, 3, true)]
    [InlineData(3, 3, false)]
    [InlineData(4, 2, false)]
    [InlineData(0, 0, false)]
    public void Fits_ReservesLastColumnAndRow(int w, int h, bool expected)
    {
        Assert.Equal(expected, VisualPolicy.Fits("abc\ndef", w, h));
    }

    [Fact]
    public void Options_DefaultToTextMode()
    {
        Assert.True(VisualOptions.TryParse(Array.Empty<string>(), out var options, out _));
        Assert.False(options.Enabled);
        Assert.Equal(200, options.DelayMilliseconds);
    }

    [Theory]
    [InlineData("--visual", 200)]
    [InlineData("--visual --delay 0", 0)]
    [InlineData("--visual --delay 1000", 1000)]
    [InlineData("--delay 50 --visual", 50)]
    public void Options_AcceptValidVisualArguments(string input, int delay)
    {
        Assert.True(VisualOptions.TryParse(input.Split(' '), out var options, out _));
        Assert.True(options.Enabled);
        Assert.Equal(delay, options.DelayMilliseconds);
    }

    [Theory]
    [InlineData("--unknown")]
    [InlineData("--delay 50")]
    [InlineData("--visual --delay")]
    [InlineData("--visual --delay -1")]
    [InlineData("--visual --delay 1001")]
    [InlineData("--visual --delay abc")]
    [InlineData("--visual --visual")]
    [InlineData("--visual --delay 10 --delay 20")]
    public void Options_RejectInvalidArguments(string input)
    {
        Assert.False(VisualOptions.TryParse(input.Split(' '), out _, out string error));
        Assert.NotEmpty(error);
    }

    [Fact]
    public void Simulator_ReportsRealStepsAndStopsAtCollision()
    {
        var steps = new List<SimulationStep>();
        var result = new Simulator().Run(new Room(2, 2), Truck(),
            new[] { Command.Forward, Command.Forward, Command.Right }, steps.Add);
        Assert.False(result.IsSuccessful);
        Assert.Equal(2, steps.Count);
        Assert.Equal(1, steps[0].StepNumber);
        Assert.Equal(new Position(0, 1), steps[0].Truck.Position);
        Assert.Null(steps[0].Collision);
        Assert.Equal(2, steps[1].StepNumber);
        Assert.Equal(new Position(0, 1), steps[1].Truck.Position);
        Assert.Equal(result.Collision, steps[1].Collision);
    }

    [Fact]
    public void Renderer_ShowsTrailHeadingQueueAndStatistics()
    {
        var room = new Room(4, 4);
        var truck = Truck();
        Command[] commands = { Command.Forward, Command.Right };
        var steps = new List<SimulationStep>();
        new Simulator().Run(room, truck, commands, steps.Add);
        string frame = RoomRenderer.Render(room, truck, commands, steps, 2);
        Assert.Contains(" 1 | > ", frame);
        Assert.Contains(" 0 | * ", frame);
        Assert.Contains("Heading: East", frame);
        Assert.Contains("Queue: F [R]", frame);
        Assert.Contains("Completed: 2 | Moves: 1 | Turns: 1", frame);
        Assert.Contains("Remaining: 0 | Distance: 1 m", frame);
    }

    [Fact]
    public void Runner_AnimatesSuccessAndUsesConfiguredDelay()
    {
        var terminal = new FakeTerminal();
        var delays = new List<int>();
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, 50, delays.Add);
        var result = runner.Run(new Room(4, 4), Truck(), new[] { Command.Forward, Command.Right });
        Assert.True(result.IsSuccessful);
        Assert.Equal(3, terminal.Frames.Count);
        Assert.Equal(new[] { 50, 50 }, delays.ToArray());
        Assert.Equal(ConsoleColor.Green, terminal.Frames[^1].Color);
        Assert.Empty(output.ToString());
    }

    [Fact]
    public void Runner_StopsAnimationAtCollision()
    {
        var terminal = new FakeTerminal();
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, 0, _ => throw new InvalidOperationException());
        var result = runner.Run(new Room(1, 1), Truck(), new[] { Command.Forward, Command.Right });
        Assert.False(result.IsSuccessful);
        Assert.Equal(2, terminal.Frames.Count);
        Assert.Equal(ConsoleColor.Red, terminal.Frames[^1].Color);
        Assert.Contains("COLLISION: North wall at (0, 1)", terminal.Frames[^1].Frame);
        Assert.Contains(" 0 | X |", terminal.Frames[^1].Frame);
        Assert.Contains("Completed: 0 | Moves: 0 | Turns: 0", terminal.Frames[^1].Frame);
        Assert.Contains("1 command(s) skipped", terminal.Frames[^1].Frame);
    }

    [Theory]
    [InlineData(31, 1, 1, 0, true, 120, 50, VisualPolicy.RoomTooLarge)]
    [InlineData(4, 4, 101, 0, true, 120, 50, VisualPolicy.SequenceTooLong)]
    [InlineData(4, 4, 31, 1000, true, 120, 50, VisualPolicy.SequenceTooLong)]
    [InlineData(4, 4, 1, 0, false, 120, 50, VisualPolicy.TerminalUnavailable)]
    [InlineData(4, 4, 1, 0, true, 40, 50, VisualPolicy.TerminalTooSmall)]
    [InlineData(4, 4, 1, 0, true, 120, 5, VisualPolicy.TerminalTooSmall)]
    public void Runner_FallsBackWithoutDrawingOrWaiting(int w, int h, int count, int delay,
        bool interactive, int terminalWidth, int terminalHeight, string reason)
    {
        var terminal = new FakeTerminal { IsInteractive = interactive, Width = terminalWidth, Height = terminalHeight };
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, delay, _ => throw new Exception("Unexpected delay"));
        var commands = Enumerable.Repeat(Command.Right, count).ToArray();
        var room = new Room(w, h);
        var expected = new Simulator().Run(room, Truck(), commands);
        var actual = runner.Run(room, Truck(), commands);
        Assert.Equal(expected.IsSuccessful, actual.IsSuccessful);
        Assert.Equal(expected.FinalPosition, actual.FinalPosition);
        Assert.Equal(expected.FinalHeading, actual.FinalHeading);
        Assert.Empty(terminal.Frames);
        Assert.Contains(reason, output.ToString());
    }

    [Fact]
    public void Runner_WhenTerminalShrinks_PreservesResult()
    {
        var terminal = new FakeTerminal { ShrinkAfterFirstFrame = true };
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, 0);
        var result = runner.Run(new Room(4, 4), Truck(), new[] { Command.Forward, Command.Right });
        Assert.True(result.IsSuccessful);
        Assert.Equal(new Position(0, 1), result.FinalPosition);
        Assert.Equal(Direction.East, result.FinalHeading);
        Assert.Single(terminal.Frames);
        Assert.Contains(VisualPolicy.TerminalTooSmall, output.ToString());
    }

    [Fact]
    public void Runner_WhenTerminalDrawingFails_PreservesCollisionResult()
    {
        var terminal = new FakeTerminal { FailDrawing = true };
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, 0);
        var result = runner.Run(new Room(1, 1), Truck(), new[] { Command.Forward });
        Assert.False(result.IsSuccessful);
        Assert.Equal(new Position(0, 1), result.Collision!.AttemptedPosition);
        Assert.Contains(VisualPolicy.TerminalUnavailable, output.ToString());
    }

    [Fact]
    public void Runner_EmptyCommands_DrawsOneSuccessfulFrame()
    {
        var terminal = new FakeTerminal();
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, 200, _ => throw new Exception("Unexpected delay"));
        var result = runner.Run(new Room(1, 1), Truck(), Array.Empty<Command>());
        Assert.True(result.IsSuccessful);
        Assert.Equal(ConsoleColor.Green, Assert.Single(terminal.Frames).Color);
        Assert.Contains("Queue: (empty)", terminal.Frames[0].Frame);
    }

    [Fact]
    public void ConsoleApplication_VisualFallback_PreservesExitCodeAndOutput()
    {
        var terminal = new FakeTerminal { IsInteractive = false };
        using var input = new StringReader("1 1\n0 0 N\nF\n");
        using var output = new StringWriter();
        var runner = new VisualSimulationRunner(terminal, output, 0);
        var application = new ConsoleApplication(input, output, runner.Run);
        Assert.Equal(1, application.Run());
        Assert.Contains(VisualPolicy.TerminalUnavailable, output.ToString());
        Assert.Contains("Collision at command 1 (F)", output.ToString());
    }

    private static MonsterTruck Truck() => new(new Position(0, 0), Direction.North);

    private sealed class FakeTerminal : IVisualTerminal
    {
        public bool IsInteractive { get; init; } = true;
        public int Width { get; init; } = 120;
        public int Height { get; init; } = 50;
        public bool ShrinkAfterFirstFrame { get; init; }
        public bool FailDrawing { get; init; }
        public List<(string Frame, ConsoleColor Color)> Frames { get; } = new();
        public (int Width, int Height) GetSize() =>
            ShrinkAfterFirstFrame && Frames.Count > 0 ? (20, 5) : (Width, Height);
        public void Draw(string frame, ConsoleColor color)
        {
            if (FailDrawing) throw new IOException("Simulated terminal failure");
            Frames.Add((frame, color));
        }
    }
}
