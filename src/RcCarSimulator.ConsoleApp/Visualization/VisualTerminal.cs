namespace RcCarSimulator.ConsoleApp.Visualization;

public interface IVisualTerminal
{
    bool IsInteractive { get; }
    (int Width, int Height) GetSize();
    void Draw(string frame, ConsoleColor color);
}

public sealed class VisualTerminal : IVisualTerminal
{
    public bool IsInteractive => !Console.IsInputRedirected && !Console.IsOutputRedirected;

    public (int Width, int Height) GetSize() => (Console.WindowWidth, Console.WindowHeight);

    public void Draw(string frame, ConsoleColor color)
    {
        ConsoleColor previous = Console.ForegroundColor;
        try
        {
            Console.Clear();
            Console.ForegroundColor = color;
            Console.WriteLine(frame);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }
}
