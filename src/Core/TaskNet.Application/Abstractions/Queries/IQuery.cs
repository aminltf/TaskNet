using MediatR;

namespace TaskNet.Application.Abstractions.Queries;

public interface IQuery<TResponse> : IRequest<TResponse> { }
