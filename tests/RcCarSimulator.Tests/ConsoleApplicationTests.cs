using RcCarSimulator.ConsoleApp;
using Xunit;

namespace RcCarSimulator.Tests;

public class ConsoleApplicationTests
{
    [Fact]
    public void Run_WithSuccessfulSimulation_PrintsFinalState()
    {
        // Arrange and Act
        var result = RunApplication(
            "8 6\n2 1 N\nFFRFFLBB\n");

        // Assert
        Assert.Equal(0, result.ExitCode);

        Assert.Contains(
            "Simulation successful.", result.Output);

        Assert.Contains(
            "Final position: (4, 1)", result.Output);

        Assert.Contains(
            "Final heading: N", result.Output);

        Assert.DoesNotContain("Error:", result.Output);

        Assert.DoesNotContain(
            "Simulation unsuccessful.", result.Output);
    }

    [Fact]
    public void Run_WithAssignmentSample_PrintsCollision()
    {
        // Arrange and Act
        var result = RunApplication(
            "8 6\n2 3 N\nFFFRFFLBB\n");

        // Assert
        Assert.Equal(1, result.ExitCode);

        Assert.Contains(
            "Simulation unsuccessful.", result.Output);

        Assert.Contains(
            "Collision at command 3 (F): "
            + "attempted position (2, 6) is outside the room.",
            result.Output);

        Assert.Contains(
            "Last valid position: (2, 5)", result.Output);

        Assert.Contains(
            "Last valid heading: N", result.Output);

        Assert.DoesNotContain(
            "Simulation successful.", result.Output);
    }

    [Fact]
    public void Run_WithInvalidInputs_AllowsCorrection()
    {
        // Arrange
        string input = "-5 6\n"
            + "8 6\n"
            + "8 3 N\n"
            + "2 3 N\n"
            + "FFX\n"
            + "FFR\n";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Equal(0, result.ExitCode);

        Assert.Contains(
            "Error: Room dimensions must be greater than zero.",
            result.Output);

        Assert.Contains(
            "Error: Starting position must be inside the room.",
            result.Output);

        Assert.Contains(
            "Error: Invalid command 'X' at position 3.",
            result.Output);

        Assert.Contains(
            "Simulation successful.", result.Output);

        Assert.Contains(
            "Final position: (2, 5)", result.Output);

        Assert.Contains(
            "Final heading: E", result.Output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("8 6\n")]
    [InlineData("8 6\n2 3 N\n")]
    [InlineData("invalid\n")]
    public void Run_WhenInputEnds_ExitsGracefully(string input)
    {
        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Equal(2, result.ExitCode);

        Assert.Contains(
            "Input ended before the simulation could start.",
            result.Output);

        Assert.DoesNotContain(
            "Simulation successful.", result.Output);

        Assert.DoesNotContain(
            "Simulation unsuccessful.", result.Output);
    }

    [Fact]
    public void Run_WithEmptyCommands_PrintsStartingState()
    {
        // Arrange and Act
        var result = RunApplication(
            "8 6\n2 3 W\n\n");

        // Assert
        Assert.Equal(0, result.ExitCode);

        Assert.Contains(
            "Simulation successful.", result.Output);

        Assert.Contains(
            "Final position: (2, 3)", result.Output);

        Assert.Contains(
            "Final heading: W", result.Output);
    }

    [Fact]
    public void Run_WithInvalidCommandAfterPossibleCollision_RejectsSequence()
    {
        // Arrange and Act
        var result = RunApplication(
            "1 1\n0 0 N\nFX\nR\n");

        // Assert
        Assert.Equal(0, result.ExitCode);

        Assert.Contains(
            "Error: Invalid command 'X' at position 2.",
            result.Output);

        Assert.DoesNotContain(
            "Simulation unsuccessful.", result.Output);

        Assert.Contains(
            "Final position: (0, 0)", result.Output);

        Assert.Contains(
            "Final heading: E", result.Output);
    }

    [Fact]
    public void Run_WithLowercaseAndExtraWhitespace_Succeeds()
    {
        // Arrange and Act
        var result = RunApplication(
            "  8   6  \n"
            + "  2   1   n  \n"
            + "  ffrfflbb  \n");

        // Assert
        Assert.Equal(0, result.ExitCode);

        Assert.Contains(
            "Final position: (4, 1)", result.Output);

        Assert.Contains(
            "Final heading: N", result.Output);

        Assert.DoesNotContain("Error:", result.Output);
    }

    [Fact]
    public void Run_WithRotationsInOneByOneRoom_Succeeds()
    {
        // Arrange and Act
        var result = RunApplication(
            "1 1\n0 0 N\nRRRR\n");

        // Assert
        Assert.Equal(0, result.ExitCode);

        Assert.Contains(
            "Simulation successful.", result.Output);

        Assert.Contains(
            "Final position: (0, 0)", result.Output);

        Assert.Contains(
            "Final heading: N", result.Output);
    }

    [Fact]
    public void Run_WithBackwardCollision_ReportsAttemptedPosition()
    {
        // Arrange and Act
        var result = RunApplication(
            "4 4\n0 1 E\nB\n");

        // Assert
        Assert.Equal(1, result.ExitCode);

        Assert.Contains(
            "Collision at command 1 (B): "
            + "attempted position (-1, 1) is outside the room.",
            result.Output);

        Assert.Contains(
            "Last valid position: (0, 1)", result.Output);

        Assert.Contains(
            "Last valid heading: E", result.Output);
    }

    [Fact]
    public void Constructor_WithNullInput_ThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new ConsoleApplication(
                null!, TextWriter.Null));

        Assert.Equal("input", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullOutput_ThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new ConsoleApplication(
                TextReader.Null, null!));

        Assert.Equal("output", exception.ParamName);
    }

    private static (int ExitCode, string Output) RunApplication(
        string input)
    {
        using var reader = new StringReader(input);
        using var writer = new StringWriter();

        var application = new ConsoleApplication(
            reader, writer);

        int exitCode = application.Run();

        return (exitCode, writer.ToString());
    }
}
