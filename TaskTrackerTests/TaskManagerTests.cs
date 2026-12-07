namespace TaskTracker.Tests;

using TaskTracker;
using Xunit;

public class TaskManagerTests
{
    [Fact]
    public void AddTask_ValidTitle_Succeeds()
    {
        // Arrange
        var manager = new TaskManager();

        // Act
        manager.AddTask("Buy milk");

        // Assert
        var tasks = manager.GetAllTasks();
        Assert.Single(tasks);
        Assert.Equal("Buy milk", tasks[0]);
    }

    [Fact]
    public void AddTask_EmptyTitle_Throws()
    {
        // Arrange
        var manager = new TaskManager();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => manager.AddTask(""));
    }

    [Fact]
    public void AddTask_WhitespaceTitle_Throws()
    {
        // Arrange
        var manager = new TaskManager();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => manager.AddTask("   "));
    }

    [Fact]
    public void AddTask_NullTitle_Throws()
    {
        // Arrange
        var manager = new TaskManager();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => manager.AddTask(null!));
    }

    [Fact]
    public void GetAllTasks_ReturnsOrderedList()
    {
        // Arrange
        var manager = new TaskManager();
        manager.AddTask("A");
        manager.AddTask("B");
        manager.AddTask("C");

        // Act
        var tasks = manager.GetAllTasks();

        // Assert
        Assert.Equal(3, tasks.Count);
        Assert.Equal("A", tasks[0]);
        Assert.Equal("B", tasks[1]);
        Assert.Equal("C", tasks[2]);
    }

    [Fact]
    public void GetAllTasks_ReturnsIndependentCopy()
    {
        // Arrange
        var manager = new TaskManager();
        manager.AddTask("A");
        var before = manager.GetAllTasks();

        // Act
        manager.AddTask("B");

        // Assert
        Assert.Single(before);
        Assert.Equal("A", before[0]);
        Assert.Equal(2, manager.GetAllTasks().Count);
    }

    [Fact]
    public void GetAllTasks_Empty()
    {
        // Arrange
        var manager = new TaskManager();

        // Act
        var tasks = manager.GetAllTasks();

        // Assert
        Assert.Empty(tasks);
        Assert.NotNull(tasks);
    }

    [Fact]
    public void AddTask_Multiple_AllPresent()
    {
        // Arrange
        var manager = new TaskManager();
        var expectedTasks = new[] { "Task 1", "Task 2", "Task 3", "Task 4", "Task 5" };

        // Act
        foreach (var task in expectedTasks)
        {
            manager.AddTask(task);
        }

        // Assert
        var tasks = manager.GetAllTasks();
        Assert.Equal(5, tasks.Count);
        for (int i = 0; i < expectedTasks.Length; i++)
        {
            Assert.Equal(expectedTasks[i], tasks[i]);
        }
    }

    [Fact]
    public void AddTask_TrimsWhitespace()
    {
        // Arrange
        var manager = new TaskManager();

        // Act
        var storedTitle = manager.AddTask("  Task with spaces  ");

        // Assert
        var tasks = manager.GetAllTasks();
        Assert.Equal("Task with spaces", tasks[0]);
        Assert.Equal("Task with spaces", storedTitle);
    }
}
