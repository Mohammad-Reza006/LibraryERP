using FluentValidation;
using FluentValidation.Results;

namespace LibraryERP.Application.Common.Cqrs;

public sealed class ApplicationValidationException : Exception
{
    public ApplicationValidationException(IReadOnlyCollection<ValidationFailure> failures)
        : base("One or more application validation errors occurred.")
    {
        ArgumentNullException.ThrowIfNull(failures);
        Failures = failures.ToArray();
    }

    public IReadOnlyCollection<ValidationFailure> Failures { get; }
}
