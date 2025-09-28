using MediatR;
using TaskNet.Application.Abstractions.Commands;
using TaskNet.Application.Abstractions.Repositories;

namespace TaskNet.Application.Common.Behaviors;

public sealed class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IUnitOfWork _uow;
    public UnitOfWorkBehavior(IUnitOfWork uow) => _uow = uow;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var response = await next();

        if (request is ICommand<TResponse>)
            await _uow.SaveChangesAsync(ct);

        return response;
    }
}
