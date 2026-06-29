using TaskManagerApi.Extensions;
using TaskManagerApi.Models;
using TaskManagerApi.Repository;

var repo = new Repository<TaskItem>();

repo.Add(new TaskItem
{
    Id = 1,
    Title = "Fix login bug",
    IsCompleted = false,
    Priority = Priority.Critical
});

repo.Add(new TaskItem
{
    Id = 2,
    Title = "Add dark mode",
    IsCompleted = false,
    Priority = Priority.Medium
});

repo.Add(new TaskItem
{
    Id = 3,
    Title = "Write unit tests",
    IsCompleted = true,
    Priority = Priority.High
});

repo.Add(new TaskItem
{
    Id = 4,
    Title = "Deploy to staging",
    IsCompleted = true,
    Priority = Priority.High
});

repo.Add(new TaskItem
{
    Id = 5,
    Title = "Update API docs",
    IsCompleted = false,
    Priority = Priority.Low
});

Console.WriteLine("=== All Tasks (Formatted Summary) ===");

Func<TaskItem, string> formatTask = task =>
    $"[{(task.IsCompleted ? "✓" : " ")}] #{task.Id,-2} | {task.Priority,-8} | {task.Title}";

var summaries = repo.GetAll().Select(formatTask);

foreach (var summary in summaries)
{
    Console.WriteLine(summary);
}

Console.WriteLine("\n=== Incomplete Tasks (Sorted by Priority) ===");

var pendingTasks = repo.GetAll()
    .FilterByStatus(false)
    .SortByPriorityDescending();

foreach (var task in pendingTasks)
{
    Console.WriteLine(formatTask(task));
}

Console.WriteLine("\n=== High or Critical Tasks (via FindAll) ===");

var importantTasks = repo.FindAll(task => task.Priority >= Priority.High);

importantTasks.ForEach(task => Console.WriteLine(formatTask(task)));

await LoadTasksAsync(repo);

static async Task LoadTasksAsync(Repository<TaskItem> repo)
{
    Console.WriteLine("\n=== [Async] Simulating data load... ===");

    await Task.Delay(500);

    var completedTasks = repo.GetAll().FilterByStatus(true);

    Console.WriteLine($"Loaded {completedTasks.Count()} completed task(s):");

    foreach (var task in completedTasks)
    {
        Console.WriteLine($"✓ {task.Title}");
    }
}
Console.ReadKey();