using System.Globalization;

namespace RcCarSimulator.ConsoleApp.Visualization;

public sealed record VisualOptions(bool Enabled, int DelayMilliseconds)
{
    public const int DefaultDelay = 200;
    public const int MaximumDelay = 1000;

    public static bool TryParse(string[] args, out VisualOptions options, out string error)
    {
        options = new VisualOptions(false, DefaultDelay);
        error = string.Empty;
        bool visual = false;
        bool hasDelay = false;
        int delay = DefaultDelay;

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--visual" && !visual)
            {
                visual = true;
            }
            else if (args[i] == "--delay" && !hasDelay && i + 1 < args.Length
                && int.TryParse(args[i + 1], NumberStyles.None,
                    CultureInfo.InvariantCulture, out int parsed)
                && parsed >= 0 && parsed <= MaximumDelay)
            {
                delay = parsed;
                hasDelay = true;
                i++;
            }
            else
            {
                error = "Invalid arguments. Use --visual [--delay 0-1000].";
                return false;
            }
        }

        if (hasDelay && !visual)
        {
            error = "--delay requires --visual.";
            return false;
        }

        options = new VisualOptions(visual, delay);
        return true;
    }
}
