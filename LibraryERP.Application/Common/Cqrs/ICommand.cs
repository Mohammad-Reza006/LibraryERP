namespace LibraryERP.Application.Common.Cqrs;

public interface ICommand;

public interface ICommand<TResponse> : ICommand;
