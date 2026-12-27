using LibraryERP.Application.Common.Cqrs;
using LibraryERP.Web.Validation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LibraryERP.Web.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    IHostEnvironment environment,
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
            httpContext.Request.Method,
            httpContext.Request.Path);

        if (exception is ApplicationValidationException applicationValidationException)
        {
            var errors = applicationValidationException.Failures
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            var validationProblem = ApiProblemDetails.CreateValidationProblemDetails(httpContext, errors);
            await WriteProblemDetailsAsync(httpContext, validationProblem);
            return true;
        }

        var problem = ApiProblemDetails.CreateProblemDetails(
            httpContext,
            StatusCodes.Status500InternalServerError,
            "An unexpected server error occurred.",
            "https://tools.ietf.org/html/rfc9110#section-15.6.1");

        if (environment.IsDevelopment())
        {
            problem.Detail = exception.Message;
        }

        await WriteProblemDetailsAsync(httpContext, problem);
        return true;
    }

    private async Task WriteProblemDetailsAsync(HttpContext httpContext, ProblemDetails problem)
    {
        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }
}
