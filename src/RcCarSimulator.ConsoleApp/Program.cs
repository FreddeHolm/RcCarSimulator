using RcCarSimulator.ConsoleApp;
using RcCarSimulator.ConsoleApp.Visualization;

if (args.Length == 1 && (args[0] is "--help" or "-h"))
{
    Console.WriteLine("Usage: RcCarSimulator [--visual [--delay 0-1000]]");
    Console.WriteLine("Default: text mode. Visual delay defaults to 200 ms.");
    return 0;
}

if (!VisualOptions.TryParse(args, out var options, out string error))
{
    Console.Error.WriteLine(error);
    return 2;
}

var application = options.Enabled
    ? new ConsoleApplication(Console.In, Console.Out,
        new VisualSimulationRunner(new VisualTerminal(), Console.Out,
            options.DelayMilliseconds).Run)
    : new ConsoleApplication(Console.In, Console.Out);

return application.Run();
