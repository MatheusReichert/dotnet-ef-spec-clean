using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyApp.Domain.Exceptions;

namespace MyApp.Api.Common;

public class ExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        (int status, string title, IDictionary<string, object?>? extensions) = exception switch
        {
            ValidationException ex => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                new Dictionary<string, object?>
                {
                    ["errors"] = ex.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => (object?)g.Select(e => e.ErrorMessage).ToArray())
                }),
            DomainException ex => (
                StatusCodes.Status422UnprocessableEntity,
                ex.Message,
                null),
            KeyNotFoundException ex => (
                StatusCodes.Status404NotFound,
                ex.Message,
                null),
            _ => (-1, string.Empty, null)
        };

        if (status == -1)
            return false;

        context.Response.StatusCode = status;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Extensions = extensions ?? new Dictionary<string, object?>()
            }
        });
    }
}
