using FluentValidation;
using System.Net;

namespace FlashCards.Api.App.Filters;

public class ValidationFilter<T> : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        // Find first argument assignable to T
        var argumentToValidate = context.Arguments
            .OfType<T>()
            .FirstOrDefault();

        if (argumentToValidate is null)
        {
            // No argument of type T found, just continue
            return await next(context);
        }

        var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();

        if (validator is not null)
        {
            var validationResult = await validator.ValidateAsync(argumentToValidate);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(
                    validationResult.ToDictionary(),
                    statusCode: (int)HttpStatusCode.UnprocessableEntity);
            }
        }

        return await next(context);
    }
}