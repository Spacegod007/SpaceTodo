namespace SpaceTodo.Infrastructure.Migrators;

public interface IDatabaseMigrator
{
    Task EnsureDatabaseExistsAsync(CancellationToken cancellationToken = default);
    Task ExecuteMigrationsAsync(CancellationToken cancellationToken = default);
    Task<bool> HasPendingMigrationsAsync(CancellationToken cancellationToken = default);
}