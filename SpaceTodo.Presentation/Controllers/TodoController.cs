using Asp.Versioning;

using FluentValidation;

using Microsoft.AspNetCore.Mvc;

using SpaceTodo.Application.Exceptions;
using SpaceTodo.Application.Services.TodoItems;
using SpaceTodo.Contracts.Constants;
using SpaceTodo.Contracts.Models.TodoItems;
using SpaceTodo.Presentation.Extensions;
using SpaceTodo.Presentation.Mappers;

namespace SpaceTodo.Presentation.Controllers;

[ApiVersion("1.0")]
[Route(ApiEndpointConstants.TodoItems.ControllerPath)]
[ApiController]
public class TodoController : ControllerBase
{
    private readonly ITodoItemService _todoItemService;

    public TodoController(ITodoItemService todoItemService)
    {
        _todoItemService = todoItemService;
    }

    [HttpGet(ApiEndpointConstants.TodoItems.List)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var todoItems = await _todoItemService.List(cancellationToken);
        var dtos = todoItems.ToDtos();
        return Ok(dtos);
    }

    [HttpGet(ApiEndpointConstants.TodoItems.Get)]
    public async Task<IActionResult> Get(Guid todoItemId, CancellationToken cancellationToken)
    {
        try
        {
            var todoItem = await _todoItemService.GetById(todoItemId, cancellationToken);
            var dto = todoItem.ToDto();
            return Ok(dto);
        }
        catch (EntityNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost(ApiEndpointConstants.TodoItems.Create)]
    public async Task<IActionResult> Create(TodoItemCreateOrUpdateDto model, [FromServices] IValidator<TodoItemCreateOrUpdateDto> validator, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(model, cancellationToken);
        validationResult.ApplyToModelState(ModelState);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var todoItem = model.ToTodoItem();

        await _todoItemService.Create(todoItem, cancellationToken);

        return Created();
    }

    [HttpPut(ApiEndpointConstants.TodoItems.Update)]
    public async Task<IActionResult> Update(Guid todoItemId, TodoItemCreateOrUpdateDto model, [FromServices] IValidator<TodoItemCreateOrUpdateDto> validator, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(model, cancellationToken);
        validationResult.ApplyToModelState(ModelState);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var todoItem = model.ToTodoItem();

        try
        {
            await _todoItemService.Update(todoItemId, todoItem, cancellationToken);
            return Ok();
        }
        catch (EntityNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete(ApiEndpointConstants.TodoItems.Delete)]
    public async Task<IActionResult> Delete(Guid todoItemId, CancellationToken cancellationToken)
    {
        try
        {
            await _todoItemService.Remove(todoItemId, cancellationToken);
            return NoContent();
        }
        catch (EntityNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPatch(ApiEndpointConstants.TodoItems.Complete)]
    public async Task<IActionResult> Complete(Guid todoItemId, CancellationToken cancellationToken)
    {
        try
        {
            await _todoItemService.Complete(todoItemId, cancellationToken);
            return Ok();
        }
        catch (EntityNotFoundException)
        {
            return NotFound();
        }
    }
}
