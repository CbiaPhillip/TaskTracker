namespace TaskTracker.Data;

using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}