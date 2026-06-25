using SpaceTodo.Application.UnitsOfWork;
using SpaceTodo.Infrastructure.Contexts;

namespace SpaceTodo.Infrastructure.UnitsOfWork;

internal class UnitOfWork : IUnitOfWork
{
    private readonly TodoDbContext _dbContext;

    public UnitOfWork(TodoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        _ = await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
