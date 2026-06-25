using Microsoft.EntityFrameworkCore;

using SpaceTodo.Application.Exceptions;
using SpaceTodo.Application.Repositories;
using SpaceTodo.Domain.TodoItems;
using SpaceTodo.Infrastructure.DataFilters;

namespace SpaceTodo.Infrastructure.Repositories;

internal class TodoItemRepository : ITodoItemRepository
{
    private readonly IDataFilter _dataFilter;

    public TodoItemRepository(IDataFilter dataFilter)
    {
        _dataFilter = dataFilter;
    }

    public async Task<IEnumerable<TodoItem>> List(CancellationToken cancellationToken = default)
    {
        var todoItems = await _dataFilter.TodoItems
            .ToListAsync(cancellationToken);

        return todoItems;
    }

    public async Task<TodoItem> GetById(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var todoItem = await _dataFilter.TodoItems
            .SingleOrDefaultAsync(todoItem => todoItem.Id == todoItemId, cancellationToken);

        if (todoItem is null)
        {
            throw new EntityNotFoundException(typeof(TodoItem));
        }

        return todoItem;
    }

    public Task AddAsync(TodoItem todoItem, CancellationToken cancellationToken = default) => _dataFilter.AddAsync(todoItem, cancellationToken);
    public void Update(TodoItem todoItem) => _dataFilter.Update(todoItem);
    public void Remove(TodoItem todoItem) => _dataFilter.Remove(todoItem);
}
