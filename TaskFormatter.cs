namespace TaskTracker;

public class TaskFormatter
{
    public string Format(IReadOnlyList<string> tasks)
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
            lines.Add($"  {i + 1}. {tasks[i]}");
        }

        return string.Join(Environment.NewLine, lines);
    }
}
