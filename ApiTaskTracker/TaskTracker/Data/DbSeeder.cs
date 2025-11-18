namespace TaskTrackerApi.Data;

using TaskTracker.Data;
using TaskTracker.Models;


public static class DbSeeder
{
    public static void Seed(TaskDbContext db)
    {
        if (db.Tasks.Any()) return;


        var now = DateTime.UtcNow;


        var tasks = new List<TaskItem>
        {
        //new TaskItem { Title = "Buy groceries", Description = "Milk, Eggs, Bread", Status = Status.New, Priority = Priority.Medium, DueDate = now.AddDays(2), CreatedAt = now },
        //new TaskItem { Title = "Prepare report", Description = "Monthly financial report", Status = Status.InProgress, Priority = Priority.High, DueDate = now.AddDays(1), CreatedAt = now.AddDays(-1) },
        //new TaskItem { Title = "Plan team outing", Description = "Decide location and date", Status = Status.New, Priority = Priority.Low, DueDate = null, CreatedAt = now }
        };

        db.Tasks.AddRange(tasks);
        db.SaveChanges();
    }
}