using Microsoft.EntityFrameworkCore;

using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Infrastructure.Contexts;

internal class TodoDbContext : DbContext
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    public TodoDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.HasDefaultSchema("SpaceTodo");

        var assembly = typeof(TodoDbContext).Assembly;
        _ = modelBuilder.ApplyConfigurationsFromAssembly(assembly);
    }
}
