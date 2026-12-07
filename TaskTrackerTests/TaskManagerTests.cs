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
        Assert.Equal("Buy milk", tasks[0].Title);
    }

    [Fact]
    public void AddTask_NewTask_IsPending()
    {
        var manager = new TaskManager();

        manager.AddTask("  Buy milk  ");

        var task = Assert.Single(manager.GetAllTasks());
        Assert.Equal("Buy milk", task.Title);
        Assert.False(task.IsCompleted);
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
        Assert.Equal("A", tasks[0].Title);
        Assert.Equal("B", tasks[1].Title);
        Assert.Equal("C", tasks[2].Title);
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
        Assert.Equal("A", before[0].Title);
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
            Assert.Equal(expectedTasks[i], tasks[i].Title);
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
        Assert.Equal("Task with spaces", tasks[0].Title);
        Assert.Equal("Task with spaces", storedTitle);
    }

    private static TaskManager CreateManagerWith(params string[] titles)
    {
        var manager = new TaskManager();
        foreach (var title in titles)
        {
            manager.AddTask(title);
        }

        return manager;
    }

    [Fact]
    public void CompleteTask_ValidNumber_MarksTaskCompleted()
    {
        var manager = CreateManagerWith("A", "B");

        var result = manager.CompleteTask(2);

        Assert.Equal(new TaskItem("B", true), result);
        Assert.True(manager.GetAllTasks()[1].IsCompleted);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void CompleteTask_FirstAndLastTask_MarkTheRightOne(int number)
    {
        var manager = CreateManagerWith("A", "B", "C");

        manager.CompleteTask(number);

        var tasks = manager.GetAllTasks();
        for (int i = 0; i < tasks.Count; i++)
        {
            Assert.Equal(i == number - 1, tasks[i].IsCompleted);
        }
    }

    [Fact]
    public void CompleteTask_KeepsTaskInListAndOrder()
    {
        var manager = CreateManagerWith("A", "B", "C");

        manager.CompleteTask(2);

        Assert.Equal(new[] { "A", "B", "C" }, manager.GetAllTasks().Select(t => t.Title));
    }

    [Fact]
    public void CompleteTask_DoesNotAffectOtherTasks()
    {
        var manager = CreateManagerWith("A", "B", "C");

        manager.CompleteTask(2);

        var tasks = manager.GetAllTasks();
        Assert.False(tasks[0].IsCompleted);
        Assert.True(tasks[1].IsCompleted);
        Assert.False(tasks[2].IsCompleted);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(3)]
    public void CompleteTask_NumberZeroNegativeOrTooLarge_Throws(int number)
    {
        var manager = CreateManagerWith("A", "B");

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => manager.CompleteTask(number));

        Assert.Equal("taskNumber", ex.ParamName);
        Assert.Contains("Task number must be between 1 and 2.", ex.Message);
        Assert.DoesNotContain("Actual value", ex.Message);
        Assert.All(manager.GetAllTasks(), t => Assert.False(t.IsCompleted));
    }

    [Fact]
    public void CompleteTask_EmptyList_Throws()
    {
        var manager = new TaskManager();

        Assert.Throws<ArgumentOutOfRangeException>(() => manager.CompleteTask(1));
    }

    [Fact]
    public void CompleteTask_AlreadyCompleted_Throws()
    {
        var manager = CreateManagerWith("A", "B");
        manager.CompleteTask(1);

        var ex = Assert.Throws<InvalidOperationException>(() => manager.CompleteTask(1));

        Assert.Equal("Task is already completed.", ex.Message);
        var tasks = manager.GetAllTasks();
        Assert.True(tasks[0].IsCompleted);
        Assert.False(tasks[1].IsCompleted);
    }

    [Fact]
    public void CompleteTask_EarlierSnapshot_RemainsPending()
    {
        var manager = CreateManagerWith("A");
        var before = manager.GetAllTasks();

        manager.CompleteTask(1);

        Assert.False(before[0].IsCompleted);
        Assert.True(manager.GetAllTasks()[0].IsCompleted);
    }
}
