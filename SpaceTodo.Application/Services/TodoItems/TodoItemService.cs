using SpaceTodo.Application.Exceptions;
using SpaceTodo.Application.Repositories;
using SpaceTodo.Application.UnitsOfWork;
using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Application.Services.TodoItems;

internal class TodoItemService : ITodoItemService
{
    private readonly ITodoItemRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public TodoItemService(ITodoItemRepository repository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IEnumerable<TodoItem>> List(CancellationToken cancellationToken = default)
    {
        var todoItems = await _repository.List(cancellationToken);
        return todoItems;
    }

    public async Task<TodoItem> GetById(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var todoItem = await _repository.GetById(todoItemId, cancellationToken);
        return todoItem;
    }

    public async Task Create(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        todoItem.CreatedOn = _timeProvider.GetUtcNow();

        await _repository.AddAsync(todoItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Update(Guid todoItemId, TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        var existingTodoItem = await _repository.GetById(todoItemId, cancellationToken);

        existingTodoItem.Title = todoItem.Title;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Remove(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var todoItem = await _repository.GetById(todoItemId, cancellationToken);
        
        _repository.Remove(todoItem);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Complete(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var todoItem = await _repository.GetById(todoItemId, cancellationToken);

        todoItem.CompletedOn = _timeProvider.GetUtcNow();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
