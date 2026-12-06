var tasks = new List<string>();

Console.Write("Enter task title: ");
var title = Console.ReadLine();

if (string.IsNullOrWhiteSpace(title))
{
    Console.WriteLine("Task title cannot be empty.");
    return;
}

tasks.Add(title.Trim());
Console.WriteLine($"Task added: {tasks[^1]}");
