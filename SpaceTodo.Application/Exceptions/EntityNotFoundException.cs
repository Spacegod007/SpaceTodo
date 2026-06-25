namespace SpaceTodo.Application.Exceptions;

public sealed class EntityNotFoundException : Exception
{
    public EntityNotFoundException(Type type)
        : base($"'{type.Name}' was not found")
    {
    }
}
