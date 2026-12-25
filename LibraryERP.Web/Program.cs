using LibraryERP.Application.DependencyInjection;
using LibraryERP.Infrastructure.DependencyInjection;
using LibraryERP.Web.ExceptionHandling;
using LibraryERP.Web.Validation;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationErrorHandling();
builder.Services.AddLibraryErpApplication();

var connectionString = builder.Configuration.GetConnectionString("LibraryERP");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddLibraryErpInfrastructure(connectionString);
}

builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
        ApiProblemDetails.ValidationProblem(context.HttpContext, context.ModelState);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "LibraryERP API",
        Version = "v1",
        Description = "ASP.NET Core API foundation for LibraryERP."
    });
});
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "LibraryERP API v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health");
app.MapHealthChecks("/api/v1/health");

app.Run();

public partial class Program;
