using System.Globalization;

namespace TaskTracker;

public class ConsoleApplication
{
    private readonly TaskManager _manager;
    private readonly TaskFormatter _formatter;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleApplication(TaskManager manager, TaskFormatter formatter, TextReader input, TextWriter output)
    {
        _manager = manager;
        _formatter = formatter;
        _input = input;
        _output = output;
    }

    public void Run()
    {
        while (ProcessNextInteraction())
        {
        }

        _output.WriteLine("Goodbye.");
    }

    // Returns false when the application should terminate (option 3 or end of input).
    private bool ProcessNextInteraction()
    {
        _output.WriteLine("\n1) Add  2) Display  3) Exit  4) Complete");
        _output.Write("Choose an option: ");
        var choice = _input.ReadLine();

        switch (choice)
        {
            case null:
            case "3":
                return false;
            case "1":
                AddTask();
                break;
            case "2":
                DisplayTasks();
                break;
            case "4":
                CompleteTask();
                break;
            default:
                ShowInvalidChoice();
                break;
        }

        return true;
    }

    private void AddTask()
    {
        _output.Write("Enter task title: ");
        var title = _input.ReadLine();

        try
        {
            var storedTitle = _manager.AddTask(title ?? string.Empty);
            _output.WriteLine($"Task added: {storedTitle}");
        }
        catch (ArgumentException ex)
        {
            _output.WriteLine($"Error: {ex.Message}");
        }
    }

    private void DisplayTasks()
    {
        var formatted = _formatter.Format(_manager.GetAllTasks());
        _output.WriteLine("\n" + formatted);
    }

    private void CompleteTask()
    {
        DisplayTasks();
        if (_manager.GetAllTasks().Count == 0)
        {
            return;
        }

        _output.Write("Enter task number to complete: ");
        var line = _input.ReadLine();

        if (!int.TryParse(line?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            _output.WriteLine("Error: Please enter a valid task number.");
            return;
        }

        try
        {
            var completed = _manager.CompleteTask(number);
            _output.WriteLine($"Task completed: {completed.Title}");
        }
        catch (ArgumentOutOfRangeException)
        {
            // Exception.Message appends "(Parameter '...')", so the user-facing text is built here.
            _output.WriteLine($"Error: Task number must be between 1 and {_manager.GetAllTasks().Count}.");
        }
        catch (InvalidOperationException ex)
        {
            _output.WriteLine($"Error: {ex.Message}");
        }
    }

    private void ShowInvalidChoice()
    {
        _output.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
    }
}
