using Microsoft.Extensions.DependencyInjection;

using SpaceTodo.Client.Extensions;
using SpaceTodo.Client.Models.Options;
using SpaceTodo.Frontend.Application.Services;

namespace SpaceTodo.Frontend.Application.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddFrontendApplication(Action<ApiClientOptions> configureApiClient)
        {
            _ = services.AddApiClient(configureApiClient);

            _ = services.AddTransient<ITodoItemService, TodoItemService>();

            // register services to use clients

            return services;
        }
    }
}
