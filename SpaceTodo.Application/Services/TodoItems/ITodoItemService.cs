using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Application.Services.TodoItems;

public interface ITodoItemService
{
    Task<IEnumerable<TodoItem>> List(CancellationToken cancellationToken = default);
    Task<TodoItem> GetById(Guid todoItemId, CancellationToken cancellationToken = default);
    Task Create(TodoItem todoItem, CancellationToken cancellationToken = default);
    Task Update(Guid todoItemId, TodoItem todoItem, CancellationToken cancellationToken = default);
    Task Remove(Guid todoItemId, CancellationToken cancellationToken = default);
    Task Complete(Guid todoItemId, CancellationToken cancellationToken = default);
}