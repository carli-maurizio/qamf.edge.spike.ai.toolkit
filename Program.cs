using TaskTracker;

var application = new ConsoleApplication(new TaskManager(), new TaskFormatter(), Console.In, Console.Out);
application.Run();
