using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Diagnostics;

namespace LibraryERP.Web.Validation;

public static class ApiProblemDetails
{
    public const string ProblemJsonContentType = "application/problem+json";

    public static BadRequestObjectResult ValidationProblem(
        HttpContext httpContext,
        ModelStateDictionary modelState)
    {
        var errors = modelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The supplied value is invalid."
                        : error.ErrorMessage)
                    .ToArray());

        var problem = CreateValidationProblemDetails(httpContext, errors);
        var result = new BadRequestObjectResult(problem);
        result.ContentTypes.Add(ProblemJsonContentType);
        return result;
    }

    public static ValidationProblemDetails CreateValidationProblemDetails(
        HttpContext httpContext,
        IDictionary<string, string[]> errors)
    {
        var problem = new ValidationProblemDetails(errors);
        SetCommonMetadata(
            problem,
            httpContext,
            StatusCodes.Status400BadRequest,
            "One or more validation errors occurred.",
            "https://tools.ietf.org/html/rfc9110#section-15.5.1");
        return problem;
    }

    public static ProblemDetails CreateProblemDetails(
        HttpContext httpContext,
        int status,
        string title,
        string type)
    {
        var problem = new ProblemDetails();
        SetCommonMetadata(problem, httpContext, status, title, type);
        return problem;
    }

    private static void SetCommonMetadata(
        ProblemDetails problem,
        HttpContext httpContext,
        int status,
        string title,
        string type)
    {
        problem.Status = status;
        problem.Title = title;
        problem.Type = type;
        problem.Instance = httpContext.Request.Path;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;
    }
}
