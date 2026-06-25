using FluentValidation.Results;

using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SpaceTodo.Presentation.Extensions;

public static class ValidationResultExtensions
{
    extension(ValidationResult validationResult)
    {
        public void ApplyToModelState(ModelStateDictionary modelState)
        {
            foreach (var error in validationResult.Errors)
            {
                modelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
        }
    }
}
