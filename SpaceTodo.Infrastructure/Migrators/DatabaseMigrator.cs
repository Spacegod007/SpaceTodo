using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

using SpaceTodo.Infrastructure.Contexts;

namespace SpaceTodo.Infrastructure.Migrators;

internal class DatabaseMigrator : IDatabaseMigrator
{
    private readonly TodoDbContext _todoDbContext;

    public DatabaseMigrator(TodoDbContext todoDbContext)
    {
        _todoDbContext = todoDbContext;
    }

    public async Task EnsureDatabaseExistsAsync(CancellationToken cancellationToken = default)
    {
        var databaseCreator = _todoDbContext.GetService<IRelationalDatabaseCreator>();

        var executionStrategy = _todoDbContext.Database.CreateExecutionStrategy();
        await executionStrategy.ExecuteAsync(async () =>
        {
            var databaseExists = await databaseCreator.ExistsAsync(cancellationToken);
            if (!databaseExists)
            {
                await databaseCreator.CreateAsync(cancellationToken);
            }
        });
    }

    public async Task<bool> HasPendingMigrationsAsync(CancellationToken cancellationToken = default)
    {
        var pendingMigrations = await _todoDbContext.Database.GetPendingMigrationsAsync(cancellationToken);
        return pendingMigrations.Any();
    }

    public async Task ExecuteMigrationsAsync(CancellationToken cancellationToken = default)
    {
        var executionStrategy = _todoDbContext.Database.CreateExecutionStrategy();
        await executionStrategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _todoDbContext.Database.BeginTransactionAsync(cancellationToken);
            await _todoDbContext.Database.MigrateAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        });
    }
}
