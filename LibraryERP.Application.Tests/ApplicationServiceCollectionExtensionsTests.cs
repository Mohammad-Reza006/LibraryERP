using FluentValidation;
using LibraryERP.Application.Common.Cqrs;
using LibraryERP.Application.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LibraryERP.Application.Tests;

public sealed class ApplicationServiceCollectionExtensionsTests
{
    [Fact]
    public async Task DiscoversAndExecutesResultCommandHandler()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.SendAsync<ResultCommand, int>(new ResultCommand(4));

        Assert.Equal(8, result);
    }

    [Fact]
    public async Task DiscoversAndExecutesVoidCommandHandler()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();
        var command = new VoidCommand();
        VoidCommandHandler.Reset();

        await sender.SendAsync(command);

        Assert.True(VoidCommandHandler.Executed);
    }

    [Fact]
    public async Task DiscoversAndExecutesQueryHandler()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.SendQueryAsync<TestQuery, string>(new TestQuery("Ada"));

        Assert.Equal("Hello Ada", result);
    }

    [Fact]
    public async Task MissingHandlerProducesClearIntentionalError()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => sender.SendQueryAsync<MissingQuery, string>(new MissingQuery()));

        Assert.Contains("No query handler", exception.Message);
    }

    [Fact]
    public async Task RuntimeAmbiguousHandlerRegistrationProducesClearError()
    {
        var services = new ServiceCollection();
        services.AddLibraryErpApplication();
        services.AddScoped<IQueryHandler<TestQuery, string>, TestQueryHandler>();
        services.AddScoped<IQueryHandler<TestQuery, string>, TestQueryHandler>();
        using var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => sender.SendQueryAsync<TestQuery, string>(new TestQuery("Ada")));

        Assert.Contains("Multiple query handlers", exception.Message);
    }

    [Fact]
    public async Task DiscoversAndRunsValidator()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();

        await Assert.ThrowsAsync<ApplicationValidationException>(
            () => sender.SendAsync<ResultCommand, int>(new ResultCommand(-1)));
    }

    [Fact]
    public async Task ValidationCollectsMultipleFailuresAndDoesNotExecuteHandler()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();
        ValidatedQueryHandler.Executed = false;
        ValidatedQueryNameValidator.Executed = false;
        ValidatedQueryDepartmentValidator.Executed = false;

        var exception = await Assert.ThrowsAsync<ApplicationValidationException>(
            () => sender.SendQueryAsync<ValidatedQuery, string>(
                new ValidatedQuery("", ""),
                CancellationToken.None));

        Assert.Equal(2, exception.Failures.Count);
        Assert.False(ValidatedQueryHandler.Executed);
        Assert.True(ValidatedQueryNameValidator.Executed);
        Assert.True(ValidatedQueryDepartmentValidator.Executed);
    }

    [Fact]
    public async Task SuccessfulValidationExecutesHandler()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.SendQueryAsync<ValidatedQuery, string>(
            new ValidatedQuery("Ada", "Library"));

        Assert.Equal("Ada-Library", result);
    }

    [Fact]
    public async Task CancellationTokenIsPropagatedToValidatorAndHandler()
    {
        using var provider = CreateProvider();
        var sender = provider.GetRequiredService<ISender>();
        using var source = new CancellationTokenSource();

        await sender.SendAsync<CancellationCommand, bool>(
            new CancellationCommand(),
            source.Token);

        Assert.Equal(source.Token, CancellationCommandValidator.LastToken);
        Assert.Equal(source.Token, CancellationCommandHandler.LastToken);
    }

    [Fact]
    public void ApplicationRegistrationDoesNotRequireAspNetCore()
    {
        using var provider = CreateProvider();

        Assert.NotNull(provider.GetRequiredService<ISender>());
        Assert.NotEmpty(provider.GetServices<IValidator<ResultCommand>>());
        Assert.DoesNotContain(
            typeof(ISender).Assembly.GetReferencedAssemblies(),
            reference => reference.Name?.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal) == true);
    }

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddLibraryErpApplication(typeof(ApplicationServiceCollectionExtensionsTests).Assembly);
        return services.BuildServiceProvider();
    }
}

public sealed record ResultCommand(int Value) : ICommand<int>;
public sealed class ResultCommandHandler : ICommandHandler<ResultCommand, int>
{
    public Task<int> HandleAsync(ResultCommand command, CancellationToken cancellationToken = default)
        => Task.FromResult(command.Value * 2);
}
public sealed class ResultCommandValidator : AbstractValidator<ResultCommand>
{
    public ResultCommandValidator()
    {
        RuleFor(command => command.Value).GreaterThanOrEqualTo(0);
    }
}

public sealed record VoidCommand : ICommand;
public sealed class VoidCommandHandler : ICommandHandler<VoidCommand>
{
    public static bool Executed { get; private set; }
    public static void Reset() => Executed = false;

    public Task HandleAsync(VoidCommand command, CancellationToken cancellationToken = default)
    {
        Executed = true;
        return Task.CompletedTask;
    }
}

public sealed record TestQuery(string Name) : IQuery<string>;
public sealed class TestQueryHandler : IQueryHandler<TestQuery, string>
{
    public Task<string> HandleAsync(TestQuery query, CancellationToken cancellationToken = default)
        => Task.FromResult($"Hello {query.Name}");
}

public sealed record MissingQuery : IQuery<string>;


public sealed record ValidatedQuery(string Name, string Department) : IQuery<string>;
public sealed class ValidatedQueryHandler : IQueryHandler<ValidatedQuery, string>
{
    public static bool Executed { get; set; }
    public Task<string> HandleAsync(ValidatedQuery query, CancellationToken cancellationToken = default)
    {
        Executed = true;
        return Task.FromResult($"{query.Name}-{query.Department}");
    }
}
public sealed class ValidatedQueryNameValidator : AbstractValidator<ValidatedQuery>
{
    public static bool Executed { get; set; }

    public ValidatedQueryNameValidator()
    {
        RuleFor(query => query.Name)
            .NotEmpty()
            .Must(_ =>
            {
                Executed = true;
                return true;
            });
    }
}

public sealed class ValidatedQueryDepartmentValidator : AbstractValidator<ValidatedQuery>
{
    public static bool Executed { get; set; }

    public ValidatedQueryDepartmentValidator()
    {
        RuleFor(query => query.Department)
            .NotEmpty()
            .Must(_ =>
            {
                Executed = true;
                return true;
            });
    }
}

public sealed record CancellationCommand : ICommand<bool>;
public sealed class CancellationCommandHandler : ICommandHandler<CancellationCommand, bool>
{
    public static CancellationToken LastToken { get; private set; }
    public Task<bool> HandleAsync(CancellationCommand command, CancellationToken cancellationToken = default)
    {
        LastToken = cancellationToken;
        return Task.FromResult(true);
    }
}
public sealed class CancellationCommandValidator : AbstractValidator<CancellationCommand>
{
    public static CancellationToken LastToken { get; private set; }
    public CancellationCommandValidator()
    {
        RuleFor(command => command).MustAsync((_, cancellationToken) =>
        {
            LastToken = cancellationToken;
            return Task.FromResult(true);
        });
    }
}
