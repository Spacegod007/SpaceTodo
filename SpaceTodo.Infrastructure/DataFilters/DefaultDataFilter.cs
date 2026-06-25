using SpaceTodo.Domain.TodoItems;
using SpaceTodo.Infrastructure.Contexts;

namespace SpaceTodo.Infrastructure.DataFilters;

internal class DefaultDataFilter : IDataFilter
{
    private readonly TodoDbContext _todoDbContext;

    public IQueryable<TodoItem> TodoItems => _todoDbContext.TodoItems;

    public DefaultDataFilter(TodoDbContext todoDbContext)
    {
        _todoDbContext = todoDbContext;
    }

    public async Task AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : class => await _todoDbContext.Set<TEntity>().AddAsync(entity, cancellationToken);
    public void Update<TEntity>(TEntity entity) where TEntity : class => _todoDbContext.Set<TEntity>().Update(entity);
    public void Remove<TEntity>(TEntity entity) where TEntity : class => _todoDbContext.Set<TEntity>().Remove(entity);
}
