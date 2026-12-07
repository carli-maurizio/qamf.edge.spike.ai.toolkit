namespace TaskTracker;

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();

    public string AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty or whitespace-only.", nameof(title));
        }

        var storedTitle = title.Trim();
        _tasks.Add(new TaskItem(storedTitle, false));
        return storedTitle;
    }

    public TaskItem CompleteTask(int taskNumber)
    {
        if (taskNumber < 1 || taskNumber > _tasks.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(taskNumber),
                $"Task number must be between 1 and {_tasks.Count}.");
        }

        var index = taskNumber - 1;
        var task = _tasks[index];
        if (task.IsCompleted)
        {
            throw new InvalidOperationException("Task is already completed.");
        }

        var completed = task with { IsCompleted = true };
        _tasks[index] = completed;
        return completed;
    }

    public IReadOnlyList<TaskItem> GetAllTasks()
    {
        return _tasks.ToArray();
    }
}
