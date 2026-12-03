using RcCarSimulator.Core;

namespace RcCarSimulator.ConsoleApp.Visualization;

public sealed class VisualSimulationRunner
{
    private readonly IVisualTerminal _terminal;
    private readonly TextWriter _output;
    private readonly Action<int> _delay;
    private readonly int _delayMilliseconds;

    public VisualSimulationRunner(IVisualTerminal terminal, TextWriter output,
        int delayMilliseconds, Action<int>? delay = null)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        ArgumentNullException.ThrowIfNull(output);
        if (delayMilliseconds < 0 || delayMilliseconds > VisualOptions.MaximumDelay)
            throw new ArgumentOutOfRangeException(nameof(delayMilliseconds));
        _terminal = terminal;
        _output = output;
        _delayMilliseconds = delayMilliseconds;
        _delay = delay ?? (milliseconds => Thread.Sleep(milliseconds));
    }

    public SimulationResult Run(Room room, MonsterTruck truck, Command[] commands)
    {
        var simulator = new Simulator();
        string? reason = VisualPolicy.GetFallbackReason(room, commands.Length, _delayMilliseconds);
        if (reason is not null)
            return RunInText(reason);

        try
        {
            if (!_terminal.IsInteractive)
                reason = VisualPolicy.TerminalUnavailable;
            else
            {
                string initial = RoomRenderer.Render(room, truck, commands, Array.Empty<SimulationStep>(), 0);
                var (width, height) = _terminal.GetSize();
                // Reserve enough space for later collision/status lines as well.
                if (width < 76 || !VisualPolicy.Fits(initial, width, height))
                    reason = VisualPolicy.TerminalTooSmall;
            }
        }
        catch (Exception ex) when (IsTerminalFailure(ex))
        {
            reason = VisualPolicy.TerminalUnavailable;
        }
        if (reason is not null) return RunInText(reason);

        // The simulation executes exactly once. Only bounded visual runs store a trace.
        var steps = new List<SimulationStep>();
        SimulationResult result = simulator.Run(room, truck, commands, steps.Add);
        try
        {
            for (int i = 0; i <= steps.Count; i++)
            {
                string frame = RoomRenderer.Render(room, truck, commands, steps, i);
                var (width, height) = _terminal.GetSize();
                if (width < 76 || !VisualPolicy.Fits(frame, width, height))
                {
                    WriteFallback(VisualPolicy.TerminalTooSmall);
                    break;
                }
                bool hit = i > 0 && steps[i - 1].Collision is not null;
                ConsoleColor color = hit ? ConsoleColor.Red :
                    i == steps.Count ? ConsoleColor.Green : ConsoleColor.Cyan;
                _terminal.Draw(frame, color);
                if (i < steps.Count && _delayMilliseconds > 0)
                    _delay(_delayMilliseconds);
            }
        }
        catch (Exception ex) when (IsTerminalFailure(ex))
        {
            WriteFallback(VisualPolicy.TerminalUnavailable);
        }
        return result;

        SimulationResult RunInText(string message)
        {
            WriteFallback(message);
            return simulator.Run(room, truck, commands);
        }
    }

    private void WriteFallback(string reason)
    {
        _output.WriteLine($"[Visual mode] {reason}");
        _output.WriteLine("Switching to text-based simulation. Your result will still be calculated normally.");
    }

    private static bool IsTerminalFailure(Exception ex) =>
        ex is IOException or PlatformNotSupportedException or InvalidOperationException
            or ArgumentOutOfRangeException or System.Security.SecurityException;
}
