using SpaceTodo.Contracts.Models.TodoItems;

namespace SpaceTodo.Client.Clients;

public interface ITodoItemClient
{
    Task<IEnumerable<TodoItemDto>> List(CancellationToken cancellationToken = default);
    Task<bool> Create(TodoItemCreateOrUpdateDto todoItem, CancellationToken cancellationToken = default);
    Task<bool> Update(Guid todoItemId, TodoItemCreateOrUpdateDto todoItem, CancellationToken cancellationToken = default);
    Task<bool> Delete(Guid todoItemId, CancellationToken cancellationToken = default);
    Task<bool> Complete(Guid todoItemId, CancellationToken cancellationToken = default);
}