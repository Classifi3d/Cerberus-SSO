using Application.Abstraction.CQRS;
using CSharpFunctionalExtensions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Abstraction;

public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<Result> Send<TCommand>(TCommand command, CancellationToken cancellationToken) where TCommand : ICommand
    {
        ArgumentNullException.ThrowIfNull(command);

        var validationResult = await ValidateAsync(command, cancellationToken);
        if (validationResult.IsFailure)
        {
            return validationResult;
        }

        var handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();
        return await handler.Handle(command, cancellationToken);
    }

    public async Task<Result<TResult>> Send<TCommand, TResult>(TCommand command, CancellationToken cancellationToken) where TCommand : ICommand<TResult>
    {
        ArgumentNullException.ThrowIfNull(command);

        var validationResult = await ValidateAsync(command, cancellationToken);
        if (validationResult.IsFailure)
        {
            return Result.Failure<TResult>(validationResult.Error);
        }

        var handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();
        return await handler.Handle(command, cancellationToken);
    }

    public async Task<Result<TResult>> Query<TQuery, TResult>(TQuery query, CancellationToken cancellationToken) where TQuery : IQuery<TResult>
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await ValidateAsync(query, cancellationToken);
        if (validationResult.IsFailure)
        {
            return Result.Failure<TResult>(validationResult.Error);
        }

        var handler = _serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResult>>();
        return await handler.Handle(query, cancellationToken);
    }

    private async Task<Result> ValidateAsync<TRequest>(TRequest request, CancellationToken cancellationToken)
    {
        var validationResults = await Task.WhenAll(
            _serviceProvider
                .GetServices<IValidator<TRequest>>()
                .Select(validator => validator.ValidateAsync(request, cancellationToken)));

        var errors = validationResults
            .SelectMany(result => result.Errors)
            .ToArray();

        return errors.Length > 0
            ? Result.Failure(string.Join("; ", errors.Select(error => error.ErrorMessage)))
            : Result.Success();
    }
}
