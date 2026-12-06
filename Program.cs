using TaskTracker;

var manager = new TaskManager();
var formatter = new TaskFormatter();

while (true)
{
    Console.WriteLine("\n1) Add  2) Display  3) Exit");
    Console.Write("Choose an option: ");
    var choice = Console.ReadLine();

    if (choice is null)
    {
        Console.WriteLine("Goodbye.");
        break;
    }

    switch (choice)
    {
        case "1":
            AddTask(manager);
            break;
        case "2":
            DisplayTasks(manager, formatter);
            break;
        case "3":
            Console.WriteLine("Goodbye.");
            return;
        default:
            Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
            break;
    }
}

static void AddTask(TaskManager manager)
{
    Console.Write("Enter task title: ");
    var title = Console.ReadLine();

    try
    {
        manager.AddTask(title ?? string.Empty);
        Console.WriteLine($"Task added: {title?.Trim()}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void DisplayTasks(TaskManager manager, TaskFormatter formatter)
{
    var tasks = manager.GetAllTasks();
    var formatted = formatter.Format(tasks);
    Console.WriteLine("\n" + formatted);
}
