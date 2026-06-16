using MediatR;

namespace BobelsBeauty.Application.Common;

public interface ICommand<TResponse> : IRequest<TResponse> { }
public interface ICommand : IRequest { }
