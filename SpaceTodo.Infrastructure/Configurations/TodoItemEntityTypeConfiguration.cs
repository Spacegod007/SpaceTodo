using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using SpaceTodo.Domain.TodoItems;

namespace SpaceTodo.Infrastructure.Configurations;

internal class TodoItemEntityTypeConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        _ = builder.HasKey(todoItem => todoItem.Id);
        _ = builder.Property(todoItem => todoItem.Id)
            .ValueGeneratedOnAdd();

        _ = builder.Property(todoItem => todoItem.Title)
            .HasMaxLength(TodoItemConstraints.TitleMaxLength);

        _ = builder.Property(todoItem => todoItem.CreatedOn)
            .IsRequired();

        _ = builder.Property(todoItem => todoItem.CompletedOn)
            .IsRequired(false);
    }
}
