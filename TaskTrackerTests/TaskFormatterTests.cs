namespace TaskTracker.Tests;

using TaskTracker;
using Xunit;

public class TaskFormatterTests
{
    [Fact]
    public void Format_EmptyList_ReturnsEmptyMessage()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var tasks = new List<string>().AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        Assert.Equal("No tasks to display.", result);
    }

    [Fact]
    public void Format_SingleTask_FormatsCorrectly()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var tasks = new List<string> { "Buy milk" }.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        var expected = "Tasks (1 total):\n  1. Buy milk";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Format_MultipleTasks_FormatsCorrectly()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var tasks = new List<string> { "A", "B", "C" }.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        var expected = "Tasks (3 total):\n  1. A\n  2. B\n  3. C";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Format_ManyTasks_NumberingCorrect()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var taskList = new List<string>();
        for (int i = 1; i <= 15; i++)
        {
            taskList.Add($"Task {i}");
        }
        var tasks = taskList.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        Assert.Contains("Tasks (15 total):", result);
        Assert.Contains("  1. Task 1", result);
        Assert.Contains("  10. Task 10", result);
        Assert.Contains("  15. Task 15", result);
    }

    [Fact]
    public void Format_SpecialCharacters_Preserved()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var tasks = new List<string> { @"Task: ""Special"" chars!" }.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        Assert.Contains(@"Task: ""Special"" chars!", result);
    }
}
