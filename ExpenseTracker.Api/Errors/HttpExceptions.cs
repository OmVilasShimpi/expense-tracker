using Microsoft.AspNetCore.Http;

namespace ExpenseTracker.Api.Errors;

public class HttpException : Exception
{
    public int StatusCode { get; }
    public string? Title { get; }
    public object? Errors { get; }

    public HttpException(int statusCode, string? title = null, string? message = null, object? errors = null)
        : base(message ?? title)
    {
        StatusCode = statusCode;
        Title = title;
        Errors = errors;
    }
}

public class BadRequestException : HttpException
{
    public BadRequestException(string message, object? errors = null)
        : base(StatusCodes.Status400BadRequest, "Bad Request", message, errors) { }
}

public class UnauthorizedException : HttpException
{
    public UnauthorizedException(string message = "Unauthorized")
        : base(StatusCodes.Status401Unauthorized, "Unauthorized", message) { }
}

public class ForbiddenException : HttpException
{
    public ForbiddenException(string message = "Forbidden")
        : base(StatusCodes.Status403Forbidden, "Forbidden", message) { }
}

public class NotFoundException : HttpException
{
    public NotFoundException(string message = "Not Found")
        : base(StatusCodes.Status404NotFound, "Not Found", message) { }
}

public class ConflictException : HttpException
{
    public ConflictException(string message = "Conflict", object? errors = null)
        : base(StatusCodes.Status409Conflict, "Conflict", message, errors) { }
}

public class UnprocessableEntityException : HttpException
{
    public UnprocessableEntityException(string message = "Unprocessable Entity", object? errors = null)
        : base(StatusCodes.Status422UnprocessableEntity, "Unprocessable Entity", message, errors) { }
}
