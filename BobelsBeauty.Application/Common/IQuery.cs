using MediatR;

namespace BobelsBeauty.Application.Common;

public interface IQuery<TResponse> : IRequest<TResponse> { }
