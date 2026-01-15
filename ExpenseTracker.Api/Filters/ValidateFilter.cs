using FluentValidation;

namespace ExpenseTracker.Api.Filters;

public class ValidateFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        // Find the DTO argument of type T in the endpoint parameters
        var model = context.Arguments.OfType<T>().FirstOrDefault();
        if (model is null)
            return await next(context);

        // Resolve validator from DI
        var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();
        if (validator is null)
            return await next(context);

        var result = await validator.ValidateAsync(model);
        if (result.IsValid)
            return await next(context);

        // Return ValidationProblem (400) with proper structure
        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        return Results.ValidationProblem(errors);
    }
}
