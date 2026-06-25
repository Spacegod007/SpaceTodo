using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using SpaceTodo.Application.Repositories;
using SpaceTodo.Application.UnitsOfWork;
using SpaceTodo.Infrastructure.Contexts;
using SpaceTodo.Infrastructure.DataFilters.Factories;
using SpaceTodo.Infrastructure.Migrators;
using SpaceTodo.Infrastructure.Models.Options;
using SpaceTodo.Infrastructure.Repositories;
using SpaceTodo.Infrastructure.UnitsOfWork;

namespace SpaceTodo.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IHostApplicationBuilder builder)
    {
        public IServiceCollection AddInfrastructure(Action<InfrastructureOptions> configureOptions)
        {
            var services = builder.Services;

            _ = services.AddOptions<InfrastructureOptions>()
                .Configure(configureOptions)
                .Validate(infastructureOptions => infastructureOptions.SqlConnectionName.Trim() != string.Empty, $"{nameof(InfrastructureOptions.SqlConnectionName)} should never be empty")
                .ValidateOnStart();

            InfrastructureOptions options = new();
            configureOptions.Invoke(options);

            builder.AddSqlServerDbContext<TodoDbContext>(options.SqlConnectionName);

            _ = services.AddScoped<DataFilterFactory>();
            _ = services.AddScoped(provider => provider.GetRequiredService<DataFilterFactory>().Create());

            _ = services.AddScoped<ITodoItemRepository, TodoItemRepository>();
            _ = services.AddScoped<IUnitOfWork, UnitOfWork>();

            _ = services.AddSingleton(TimeProvider.System);

            _ = services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();

            return services;
        }
    }
}
