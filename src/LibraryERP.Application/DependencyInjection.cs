using LibraryERP.Application.Books;
using LibraryERP.Application.Dashboard;
using LibraryERP.Application.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryERP.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<BookService>();
        services.AddScoped<TransactionService>();
        services.AddScoped<DashboardService>();
        return services;
    }
}