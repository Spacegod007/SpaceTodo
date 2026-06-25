using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Infrastructure.DataFilters;

internal interface IDataFilter
{
    IQueryable<TodoItem> TodoItems { get; }

    Task AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : class;
    void Remove<TEntity>(TEntity entity) where TEntity : class;
    void Update<TEntity>(TEntity entity) where TEntity : class;
}
