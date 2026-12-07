namespace TaskTracker;

public class TaskFormatter
{
    public string Format(IReadOnlyList<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            return "No tasks to display.";
        }

        var lines = new List<string>
        {
            $"Tasks ({tasks.Count} total):"
        };

        for (int i = 0; i < tasks.Count; i++)
        {
            var marker = tasks[i].IsCompleted ? "[x]" : "[ ]";
            lines.Add($"  {i + 1}. {marker} {tasks[i].Title}");
        }

        return string.Join(Environment.NewLine, lines);
    }
}
