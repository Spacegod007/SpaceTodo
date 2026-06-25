using SpaceTodo.Infrastructure.Contexts;

namespace SpaceTodo.Infrastructure.DataFilters.Factories;

internal class DataFilterFactory
{
    private readonly TodoDbContext _dbContext;

    public DataFilterFactory(TodoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IDataFilter Create()
    {
        var dataFilter = new DefaultDataFilter(_dbContext);
        return dataFilter;
    }
}
