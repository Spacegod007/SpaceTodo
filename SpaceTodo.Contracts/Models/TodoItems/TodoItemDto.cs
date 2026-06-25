namespace SpaceTodo.Contracts.Models.TodoItems;

public class TodoItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset CreatedOn { get; set; }
    public DateTimeOffset? CompletedOn { get; set; }
    public bool IsCompleted => CompletedOn.HasValue;
}
