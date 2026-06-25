using SpaceTodo.Client.Clients;
using SpaceTodo.Contracts.Models.TodoItems;

namespace SpaceTodo.Frontend.Application.Services;

internal class TodoItemService : ITodoItemService
{
    private readonly ITodoItemClient _todoItemClient;

    public TodoItemService(ITodoItemClient todoItemClient)
    {
        _todoItemClient = todoItemClient;
    }

    public async Task<IEnumerable<TodoItemDto>> List(CancellationToken cancellationToken = default)
    {
        var list = await _todoItemClient.List(cancellationToken);

        // custom logic here
        // for example caching

        return list;
    }

    public async Task<bool> Create(TodoItemCreateOrUpdateDto todoItem, CancellationToken cancellationToken = default)
    {
        // handle logical operations

        var result = await _todoItemClient.Create(todoItem, cancellationToken);

        // handle list update logic for automatic client-side tracking

        return result;
    }
}
