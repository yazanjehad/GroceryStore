using FluentValidation;
using GroceryStore.Core.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GroceryStore.API.Filters;

public sealed class ValidationFilter(
    IServiceProvider serviceProvider,
    ILocalizationService localization) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (serviceProvider.GetService(validatorType) is not IValidator validator) continue;

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                foreach (var failure in result.Errors)
                {
                    var key = string.IsNullOrWhiteSpace(failure.PropertyName) ? "general" : failure.PropertyName;
                    if (!errors.TryGetValue(key, out var list))
                    {
                        list = [];
                        errors[key] = list;
                    }
                    list.Add(localization.GetMessage(failure.ErrorMessage));
                }
            }
        }

        if (errors.Count > 0)
        {
            var dict = new Dictionary<string, string[]>(errors.Count, StringComparer.OrdinalIgnoreCase);
            foreach (var (key, list) in errors)
            {
                dict[key] = [.. list];
            }

            var payload = ApiResponse<object>.Fail(
                messageKey: "common.validation_failed",
                message: localization.GetMessage("common.validation_failed"),
                errors: dict);

            context.Result = new BadRequestObjectResult(payload);
            return;
        }

        await next();
    }
}