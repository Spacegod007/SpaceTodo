using Microsoft.Extensions.Hosting;

using OpenTelemetry.Trace;

using SpaceTodo.Infrastructure.Migrators;

namespace SpaceTodo.MigrationRunner;

internal class Worker : BackgroundService
{
    private readonly Tracer _tracer;
    private readonly IDatabaseMigrator _databaseMigrator;
    private readonly IHostApplicationLifetime _hostApplicationLifetime;

    public Worker(
        Tracer tracer,
        IDatabaseMigrator databaseMigrator,
        IHostApplicationLifetime hostApplicationLifetime)
    {
        _tracer = tracer;
        _databaseMigrator = databaseMigrator;
        _hostApplicationLifetime = hostApplicationLifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using (var span = _tracer.StartActiveSpan("Performing database migrations"))
        {
            try
            {
                await _databaseMigrator.EnsureDatabaseExistsAsync(cancellationToken);

                var hasPendingMigrations = await _databaseMigrator.HasPendingMigrationsAsync(cancellationToken);
                _ = span.SetAttribute(nameof(hasPendingMigrations), hasPendingMigrations);

                if (hasPendingMigrations)
                {
                    await _databaseMigrator.ExecuteMigrationsAsync(cancellationToken);
                    _ = span.AddEvent("Finished performing database migrations");
                }
            }
            catch (Exception ex)
            {
                span.SetStatus(Status.Error);
                _ = span.RecordException(ex);

                throw;
            }
        }

        _hostApplicationLifetime.StopApplication();
    }
}
