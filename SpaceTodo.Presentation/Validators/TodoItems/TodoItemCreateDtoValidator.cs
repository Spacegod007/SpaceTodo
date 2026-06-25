using FluentValidation;

using SpaceTodo.Contracts.Models.TodoItems;
using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Presentation.Validators.TodoItems;

public class TodoItemCreateDtoValidator : AbstractValidator<TodoItemCreateOrUpdateDto>
{
    public TodoItemCreateDtoValidator()
    {
        _ = RuleFor(item => item.Title)
            .NotEmpty()
            .MaximumLength(TodoItemConstraints.TitleMaxLength);
    }
}
