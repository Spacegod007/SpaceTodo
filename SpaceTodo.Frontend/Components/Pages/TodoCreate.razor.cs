using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

using SpaceTodo.Contracts.Models.TodoItems;
using SpaceTodo.Frontend.Application.Services;
using SpaceTodo.Frontend.Constants;

namespace SpaceTodo.Frontend.Components.Pages;

public partial class TodoCreate
{
    private readonly ITodoItemService _todoItemService;
    private readonly NavigationManager _navigationManager;
    private TodoItemCreateOrUpdateDto _model = new();

    public TodoCreate(ITodoItemService todoItemService, NavigationManager navigationManager)
    {
        _todoItemService = todoItemService;
        _navigationManager = navigationManager;
    }

    private async Task ValidSubmit(EditContext args)
    {
        var isSuccess = await _todoItemService.Create(_model);
        if (isSuccess)
        {
            _navigationManager.NavigateTo(PageConstants.TodoPage);
        }
    }
}