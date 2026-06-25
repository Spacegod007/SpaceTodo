using Microsoft.Extensions.DependencyInjection;

using SpaceTodo.Client.Clients;
using SpaceTodo.Client.Models.Options;
using SpaceTodo.Contracts.Constants;

namespace SpaceTodo.Client.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApiClient(Action<ApiClientOptions> configureOptions)
        {
            ApiClientOptions options = new();
            configureOptions.Invoke(options);

            _ = services.AddHttpClient<ITodoItemClient, TodoItemClient>(client =>
            {
                client.BaseAddress = options.BaseAddressUri;
            });

            return services;
        }
    }
}
