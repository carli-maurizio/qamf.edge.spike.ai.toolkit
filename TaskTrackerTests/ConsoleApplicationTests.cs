namespace TaskTracker.Tests;

using TaskTracker;
using Xunit;

public class ConsoleApplicationTests
{
    private static readonly string Menu =
        "\n1) Add  2) Display  3) Exit  4) Complete" + Environment.NewLine + "Choose an option: ";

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
        Assert.Contains("1. [ ] Buy milk", output);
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

        Assert.Contains("Invalid choice. Please enter 1, 2, 3, or 4.", output);
        Assert.EndsWith("Goodbye." + Environment.NewLine, output);
    }

    private const string CompletePrompt = "Enter task number to complete: ";

    private static string AddTasksThen(int taskCount, string commands)
    {
        var input = string.Concat(Enumerable.Range(1, taskCount).Select(i => $"1\nTask {i}\n"));
        return RunWithInput(input + commands);
    }

    [Fact]
    public void Run_CompleteTask_ListsTasksThenPromptsThenConfirms()
    {
        var output = AddTasksThen(1, "4\n1\n2\n3\n");

        var listIndex = output.IndexOf("1. [ ] Task 1", StringComparison.Ordinal);
        var promptIndex = output.IndexOf(CompletePrompt, StringComparison.Ordinal);
        Assert.True(listIndex >= 0 && listIndex < promptIndex);
        Assert.Contains("Task completed: Task 1" + Environment.NewLine, output);
        Assert.Contains("1. [x] Task 1", output);
        Assert.Equal(1, CountOccurrences(output, "1. [x] Task 1"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void Run_CompleteFirstOrLast_OnlyThatTaskIsCompleted(int number)
    {
        var output = AddTasksThen(3, $"4\n{number}\n2\n3\n");

        var finalList = output[output.LastIndexOf("Tasks (3 total):", StringComparison.Ordinal)..];
        Assert.Equal(1, CountOccurrences(finalList, "[x]"));
        Assert.Contains($"{number}. [x] Task {number}", finalList);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("3")]
    public void Run_CompleteOutOfRange_ShowsErrorAndChangesNothing(string number)
    {
        var output = AddTasksThen(2, $"4\n{number}\n2\n3\n");

        Assert.Contains("Error: Task number must be between 1 and 2." + Environment.NewLine, output);
        Assert.DoesNotContain("Parameter", output);
        Assert.DoesNotContain("[x]", output);
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("+1")]
    [InlineData("-1")]
    [InlineData("99999999999")]
    public void Run_CompleteInvalidNumber_ShowsErrorAndChangesNothing(string text)
    {
        var output = AddTasksThen(2, $"4\n{text}\n2\n3\n");

        Assert.Contains("Error: Please enter a valid task number." + Environment.NewLine, output);
        Assert.DoesNotContain("[x]", output);
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }

    [Fact]
    public void Run_CompleteNumberWithSurroundingWhitespace_CompletesTask()
    {
        var output = AddTasksThen(1, "4\n 1 \n3\n");

        Assert.Contains("Task completed: Task 1", output);
    }

    [Fact]
    public void Run_EndOfInputAtCompletePrompt_ShowsErrorThenMenuThenSingleGoodbye()
    {
        var output = AddTasksThen(1, "4\n");

        const string error = "Error: Please enter a valid task number.";
        Assert.EndsWith(error + Environment.NewLine + Menu + "Goodbye." + Environment.NewLine, output);
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }

    [Fact]
    public void Run_CompleteSameTaskTwice_ShowsAlreadyCompletedError()
    {
        var output = AddTasksThen(1, "4\n1\n4\n1\n2\n3\n");

        Assert.Contains("Error: Task is already completed." + Environment.NewLine, output);
        var finalList = output[output.LastIndexOf("Tasks (1 total):", StringComparison.Ordinal)..];
        Assert.Equal(1, CountOccurrences(finalList, "[x]"));
    }

    [Fact]
    public void Run_CompleteWithNoTasks_ShowsEmptyMessageWithoutPrompt()
    {
        var output = RunWithInput("4\n3\n");

        Assert.Contains("No tasks to display.", output);
        Assert.DoesNotContain(CompletePrompt, output);
        Assert.Equal(2, CountOccurrences(output, "Choose an option: "));
        Assert.Equal(1, CountOccurrences(output, "Goodbye."));
    }
}
