using Microsoft.Extensions.DependencyInjection;

using SpaceTodo.Application.Services.TodoItems;

namespace SpaceTodo.Application.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication()
        {
            _ = services.AddTransient<ITodoItemService, TodoItemService>();

            return services;
        }
    }
}
