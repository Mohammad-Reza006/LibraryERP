using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryERP.Application.Common.Cqrs;

internal sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    public async Task<TResponse> SendQueryAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResponse>
    {
        ArgumentNullException.ThrowIfNull(query);
        await ValidateAsync(query, cancellationToken).ConfigureAwait(false);

        var handlers = serviceProvider.GetServices<IQueryHandler<TQuery, TResponse>>().ToArray();
        if (handlers.Length == 0)
        {
            throw new InvalidOperationException(
                $"No query handler is registered for '{typeof(TQuery).Name}' returning '{typeof(TResponse).Name}'.");
        }
        if (handlers.Length > 1)
        {
            throw new InvalidOperationException(
                $"Multiple query handlers are registered for '{typeof(TQuery).Name}' returning '{typeof(TResponse).Name}'.");
        }
        var handler = handlers[0];

        return await handler.HandleAsync(query, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TResponse> SendAsync<TCommand, TResponse>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand<TResponse>
    {
        ArgumentNullException.ThrowIfNull(command);
        await ValidateAsync(command, cancellationToken).ConfigureAwait(false);

        var handlers = serviceProvider.GetServices<ICommandHandler<TCommand, TResponse>>().ToArray();
        if (handlers.Length == 0)
        {
            throw new InvalidOperationException(
                $"No command handler is registered for '{typeof(TCommand).Name}' returning '{typeof(TResponse).Name}'.");
        }
        if (handlers.Length > 1)
        {
            throw new InvalidOperationException(
                $"Multiple command handlers are registered for '{typeof(TCommand).Name}' returning '{typeof(TResponse).Name}'.");
        }
        var handler = handlers[0];

        return await handler.HandleAsync(command, cancellationToken).ConfigureAwait(false);
    }

    public async Task SendAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        ArgumentNullException.ThrowIfNull(command);
        await ValidateAsync(command, cancellationToken).ConfigureAwait(false);

        var handlers = serviceProvider.GetServices<ICommandHandler<TCommand>>().ToArray();
        if (handlers.Length == 0)
        {
            throw new InvalidOperationException(
                $"No command handler is registered for '{typeof(TCommand).Name}'.");
        }
        if (handlers.Length > 1)
        {
            throw new InvalidOperationException(
                $"Multiple command handlers are registered for '{typeof(TCommand).Name}'.");
        }
        var handler = handlers[0];

        await handler.HandleAsync(command, cancellationToken).ConfigureAwait(false);
    }

    private async Task ValidateAsync<TRequest>(TRequest request, CancellationToken cancellationToken)
    {
        var validators = serviceProvider.GetServices<IValidator<TRequest>>();
        var failures = new List<ValidationFailure>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(
                new ValidationContext<TRequest>(request),
                cancellationToken).ConfigureAwait(false);
            failures.AddRange(result.Errors);
        }

        if (failures.Count > 0)
        {
            throw new ApplicationValidationException(failures);
        }
    }
}
