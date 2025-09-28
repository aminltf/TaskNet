using MediatR;

namespace TaskNet.Application.Abstractions.Commands;

public interface ICommand<TResponse> : IRequest<TResponse> { }
