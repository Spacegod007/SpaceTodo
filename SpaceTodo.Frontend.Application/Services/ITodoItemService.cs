using SpaceTodo.Contracts.Models.TodoItems;

namespace SpaceTodo.Frontend.Application.Services;

public interface ITodoItemService
{
    Task<bool> Create(TodoItemCreateOrUpdateDto todoItem, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoItemDto>> List(CancellationToken cancellationToken = default);
}