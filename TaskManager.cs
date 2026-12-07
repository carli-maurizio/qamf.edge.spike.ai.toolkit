namespace TaskTracker;

public class TaskManager
{
    private readonly List<string> _tasks = new();

    public string AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty or whitespace-only.", nameof(title));
        }

        var storedTitle = title.Trim();
        _tasks.Add(storedTitle);
        return storedTitle;
    }

    public IReadOnlyList<string> GetAllTasks()
    {
        return _tasks.ToArray();
    }
}
