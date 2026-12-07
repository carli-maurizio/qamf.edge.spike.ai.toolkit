namespace TaskTracker.Tests;

using TaskTracker;
using Xunit;

public class ConsoleApplicationTests
{
    private static readonly string Menu =
        "\n1) Add  2) Display  3) Exit" + Environment.NewLine + "Choose an option: ";

    private static string RunWithInput(string input)
    {
        var output = new StringWriter();
        var app = new ConsoleApplication(new TaskManager(), new TaskFormatter(), new StringReader(input), output);

        app.Run();

        return output.ToString();
    }

    private static int CountOccurrences(string text, string value)
    {
        return text.Split(value).Length - 1;
    }

    [Fact]
    public void Run_ExitOption_WritesGoodbyeOnce()
    {
        var output = RunWithInput("3\n");

        Assert.EndsWith("Goodbye." + Environment.NewLine, output);
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }

    [Fact]
    public void Run_EndOfInputAtMenu_WritesGoodbyeOnce()
    {
        var output = RunWithInput(string.Empty);

        Assert.Equal(Menu + "Goodbye." + Environment.NewLine, output);
    }

    [Fact]
    public void Run_AddThenDisplay_ShowsConfirmationAndTask()
    {
        var output = RunWithInput("1\nBuy milk\n2\n3\n");

        Assert.Contains("Task added: Buy milk", output);
        Assert.Contains("1. Buy milk", output);
    }

    [Fact]
    public void Run_TitleWithWhitespace_ConfirmationShowsTrimmedTitle()
    {
        var output = RunWithInput("1\n  Buy milk  \n3\n");

        Assert.Contains("Task added: Buy milk" + Environment.NewLine, output);
    }

    [Fact]
    public void Run_EmptyTitle_ShowsErrorAndKeepsRunning()
    {
        var output = RunWithInput("1\n\n2\n3\n");

        Assert.Contains("Error: Task title cannot be empty or whitespace-only.", output);
        Assert.Contains("No tasks to display.", output);
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }

    [Fact]
    public void Run_EndOfInputAtTitlePrompt_ShowsErrorThenSingleGoodbye()
    {
        var output = RunWithInput("1\n");

        Assert.Contains("Error: Task title cannot be empty or whitespace-only.", output);
        Assert.EndsWith("Goodbye." + Environment.NewLine, output);
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }

    [Fact]
    public void Run_InvalidChoice_ShowsMessageAndKeepsRunning()
    {
        var output = RunWithInput("x\n3\n");

        Assert.Contains("Invalid choice. Please enter 1, 2, or 3.", output);
        Assert.EndsWith("Goodbye." + Environment.NewLine, output);
    }
}
