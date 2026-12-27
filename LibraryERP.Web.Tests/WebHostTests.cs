using System.Net;
using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using LibraryERP.Application.Common.Cqrs;
using LibraryERP.Web.ExceptionHandling;
using LibraryERP.Web.Validation;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LibraryERP.Web.Tests;

public sealed class WebHostTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly IProblemDetailsService _problemDetailsService;

    public WebHostTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _problemDetailsService = factory.Services.GetRequiredService<IProblemDetailsService>();
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/api/v1/health")]
    public async Task HealthEndpointsReturnOk(string path)
    {
        await using var factory = _factory.WithWebHostBuilder(builder =>
            builder.UseEnvironment("Development"));
        var client = factory.CreateClient();

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SwaggerJsonIsAccessibleInDevelopment()
    {
        await using var factory = _factory.WithWebHostBuilder(builder =>
            builder.UseEnvironment("Development"));
        var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("application/json", response.Content.Headers.ContentType?.ToString());
    }

    [Fact]
    public async Task SwaggerJsonIsUnavailableInProduction()
    {
        await using var factory = _factory.WithWebHostBuilder(builder =>
            builder.UseEnvironment("Production"));
        var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ApplicationValidationReturnsConsistentProblemDetails()
    {
        var handler = CreateExceptionHandler(false);
        var context = CreateHttpContext("/api/v1/test");
        var failures = new[]
        {
            new ValidationFailure("Name", "Name is required."),
            new ValidationFailure("Name", "Name must be at least 3 characters."),
            new ValidationFailure("Department", "Department is required.")
        };

        var handled = await handler.TryHandleAsync(
            context,
            new ApplicationValidationException(failures),
            CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal(ApiProblemDetails.ProblemJsonContentType, context.Response.ContentType);

        using var document = await ReadJson(context);
        Assert.Equal(StatusCodes.Status400BadRequest, document.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("One or more validation errors occurred.", document.RootElement.GetProperty("title").GetString());
        Assert.Equal("https://tools.ietf.org/html/rfc9110#section-15.5.1", document.RootElement.GetProperty("type").GetString());
        Assert.Equal("/api/v1/test", document.RootElement.GetProperty("instance").GetString());
        Assert.Equal("test-trace", document.RootElement.GetProperty("traceId").GetString());
        Assert.Equal(2, document.RootElement.GetProperty("errors").GetProperty("Name").GetArrayLength());
    }

    [Fact]
    public async Task UnexpectedExceptionReturns500AndHidesDetailsInProduction()
    {
        var handler = CreateExceptionHandler(false);
        var context = CreateHttpContext("/api/v1/test");

        var handled = await handler.TryHandleAsync(
            context,
            new InvalidOperationException("database password in error"),
            CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal(ApiProblemDetails.ProblemJsonContentType, context.Response.ContentType);

        using var document = await ReadJson(context);
        Assert.Equal(StatusCodes.Status500InternalServerError, document.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("An unexpected server error occurred.", document.RootElement.GetProperty("title").GetString());
        Assert.Equal("https://tools.ietf.org/html/rfc9110#section-15.6.1", document.RootElement.GetProperty("type").GetString());
        Assert.Equal("/api/v1/test", document.RootElement.GetProperty("instance").GetString());
        Assert.Equal("test-trace", document.RootElement.GetProperty("traceId").GetString());
        Assert.False(document.RootElement.TryGetProperty("detail", out _));
    }

    [Fact]
    public async Task UnexpectedExceptionIncludesDetailsInDevelopmentOnly()
    {
        var handler = CreateExceptionHandler(true);
        var context = CreateHttpContext("/api/v1/test");

        await handler.TryHandleAsync(
            context,
            new InvalidOperationException("development detail"),
            CancellationToken.None);

        using var document = await ReadJson(context);
        Assert.Equal("development detail", document.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public void ModelBindingErrorsReturnConsistent400ProblemDetails()
    {
        var httpContext = CreateHttpContext("/api/v1/test");
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("Name", "Name is required.");
        modelState.AddModelError("Name", "Name must be at least 3 characters.");

        var result = ApiProblemDetails.ValidationProblem(httpContext, modelState);

        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Contains(ApiProblemDetails.ProblemJsonContentType, result.ContentTypes);
        var problem = Assert.IsType<ValidationProblemDetails>(result.Value);
        Assert.Equal("/api/v1/test", problem.Instance);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("https://tools.ietf.org/html/rfc9110#section-15.5.1", problem.Type);
        Assert.Equal("test-trace", problem.Extensions["traceId"]);
        Assert.Equal(2, problem.Errors["Name"].Length);
    }

    private GlobalExceptionHandler CreateExceptionHandler(bool development)
    {
        return new GlobalExceptionHandler(
            new TestHostEnvironment(development),
            NullLogger<GlobalExceptionHandler>.Instance,
            _problemDetailsService);
    }

    private static DefaultHttpContext CreateHttpContext(string path)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = path;
        context.Response.Body = new MemoryStream();
        context.TraceIdentifier = "test-trace";
        return context;
    }

    private static async Task<JsonDocument> ReadJson(DefaultHttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonDocument.ParseAsync(context.Response.Body);
    }

    private sealed class TestHostEnvironment(bool development) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = development ? "Development" : "Production";
        public string ApplicationName { get; set; } = "LibraryERP.Web.Tests";
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
