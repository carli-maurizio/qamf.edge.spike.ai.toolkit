namespace TaskTracker;

public class TaskManager
{
    private readonly List<string> _tasks = new();

    public void AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty or whitespace-only.", nameof(title));
        }

        _tasks.Add(title.Trim());
    }

    public IReadOnlyList<string> GetAllTasks()
    {
        return _tasks.AsReadOnly();
    }
}
