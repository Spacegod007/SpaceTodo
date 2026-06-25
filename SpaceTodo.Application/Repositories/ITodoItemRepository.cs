using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Application.Repositories;

public interface ITodoItemRepository
{
    Task AddAsync(TodoItem todoItem, CancellationToken cancellationToken = default);
    Task<TodoItem> GetById(Guid todoItemId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoItem>> List(CancellationToken cancellationToken = default);
    void Remove(TodoItem todoItem);
    void Update(TodoItem todoItem);
}
