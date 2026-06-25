using SpaceTodo.Contracts.Models.TodoItems;
using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Presentation.Mappers;

public static class TodoItemMappings
{
    public static TodoItem ToTodoItem(this TodoItemCreateOrUpdateDto dto) => new()
    {
        Title = dto.Title
    };

    public static IEnumerable<TodoItemDto> ToDtos(this IEnumerable<TodoItem> todoItems) => todoItems.Select(ToDto);
    public static TodoItemDto ToDto(this TodoItem todoItem) => new()
    {
        Id = todoItem.Id,
        Title = todoItem.Title,
        CreatedOn = todoItem.CreatedOn,
        CompletedOn = todoItem.CompletedOn
    };
}
