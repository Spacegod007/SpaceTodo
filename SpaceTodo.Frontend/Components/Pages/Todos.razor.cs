using SpaceTodo.Contracts.Models.TodoItems;
using SpaceTodo.Frontend.Application.Services;

namespace SpaceTodo.Frontend.Components.Pages;

public partial class Todos
{
    private readonly ITodoItemService _todoItemService;

    private CancellationTokenSource _cancellationTokenSource = new();
    private IEnumerable<TodoItemDto> _todoItems = [];

    public Todos(ITodoItemService todoItemService)
    {
        _todoItemService = todoItemService;
    }

    protected override async Task OnInitializedAsync()
    {
        var token = _cancellationTokenSource.Token;
        _todoItems = await _todoItemService.List(token);
    }

    private object Edit(Guid id)
    {
        Console.WriteLine("show edit page");
        throw new NotImplementedException();
    }
}