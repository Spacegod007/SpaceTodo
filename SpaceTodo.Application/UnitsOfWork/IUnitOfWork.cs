using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceTodo.Application.UnitsOfWork;

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
