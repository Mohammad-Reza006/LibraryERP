using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace LibraryERP.Web.ExceptionHandling;

public static class ExceptionHandlingServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }
}
