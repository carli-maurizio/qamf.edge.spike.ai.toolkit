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
        var tasks = new List<TaskItem>().AsReadOnly();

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
        var tasks = new List<TaskItem> { new("Buy milk", false) }.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        var expected = "Tasks (1 total):" + Environment.NewLine + "  1. [ ] Buy milk";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Format_CompletedTask_ShowsCompletedMarker()
    {
        var formatter = new TaskFormatter();
        var tasks = new List<TaskItem> { new("Buy milk", true) }.AsReadOnly();

        var result = formatter.Format(tasks);

        var expected = "Tasks (1 total):" + Environment.NewLine + "  1. [x] Buy milk";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Format_MixedTasks_ShowsMarkerPerLine()
    {
        var formatter = new TaskFormatter();
        var tasks = new List<TaskItem>
        {
            new("Buy groceries", true),
            new("Write report", false),
            new("Call dentist", false)
        }.AsReadOnly();

        var result = formatter.Format(tasks);

        var expected = string.Join(Environment.NewLine,
            "Tasks (3 total):",
            "  1. [x] Buy groceries",
            "  2. [ ] Write report",
            "  3. [ ] Call dentist");
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Format_MultipleTasks_FormatsCorrectly()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var tasks = new List<TaskItem> { new("A", false), new("B", false), new("C", false) }.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        var expected = string.Join(Environment.NewLine,
            "Tasks (3 total):", "  1. [ ] A", "  2. [ ] B", "  3. [ ] C");
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Format_ManyTasks_NumberingCorrect()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var taskList = new List<TaskItem>();
        for (int i = 1; i <= 15; i++)
        {
            taskList.Add(new TaskItem($"Task {i}", false));
        }
        var tasks = taskList.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        Assert.Contains("Tasks (15 total):", result);
        Assert.Contains("  1. [ ] Task 1", result);
        Assert.Contains("  10. [ ] Task 10", result);
        Assert.Contains("  15. [ ] Task 15", result);
    }

    [Fact]
    public void Format_SpecialCharacters_Preserved()
    {
        // Arrange
        var formatter = new TaskFormatter();
        var tasks = new List<TaskItem> { new(@"Task: ""Special"" chars!", false) }.AsReadOnly();

        // Act
        var result = formatter.Format(tasks);

        // Assert
        Assert.Contains(@"Task: ""Special"" chars!", result);
    }
}
