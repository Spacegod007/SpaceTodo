using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using OpenTelemetry.Trace;

using SpaceTodo.AppHost.Shared;
using SpaceTodo.Infrastructure.Extensions;
using SpaceTodo.MigrationRunner;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHostedService<Worker>();

builder.AddInfrastructure(options =>
{
    options.SqlConnectionName = AspireInfrastructureConstants.SqlDatabaseResource;
});

builder.Services.AddSingleton(TracerProvider.Default.GetTracer(builder.Environment.ApplicationName));

var host = builder.Build();
host.Run();
