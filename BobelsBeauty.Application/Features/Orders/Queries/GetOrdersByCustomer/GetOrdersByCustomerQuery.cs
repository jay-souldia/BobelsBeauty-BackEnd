using AutoMapper;
using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Order;
using MediatR;

namespace BobelsBeauty.Application.Features.Orders.Queries.GetOrdersByCustomer;

public record GetOrdersByCustomerQuery(Guid CustomerId) : IQuery<List<OrderDto>>;

/// <summary>Commande sans paramètre : retourne les commandes du client authentifié via JWT.</summary>
public record GetMyOrdersQuery() : IQuery<List<OrderDto>>;

public class GetOrdersByCustomerHandler : IRequestHandler<GetOrdersByCustomerQuery, List<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetOrdersByCustomerHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper          = mapper;
    }

    public async Task<List<OrderDto>> Handle(GetOrdersByCustomerQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(request.CustomerId);
        return _mapper.Map<List<OrderDto>>(orders);
    }
}

public class GetMyOrdersHandler : IRequestHandler<GetMyOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public GetMyOrdersHandler(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _orderRepository    = orderRepository;
        _customerRepository = customerRepository;
        _currentUserService = currentUserService;
        _mapper             = mapper;
    }

    public async Task<List<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("Utilisateur non authentifié.");

        var customer = await _customerRepository.GetByUserIdAsync(userId);
        if (customer is null) return new List<OrderDto>();

        var orders = await _orderRepository.GetByCustomerIdAsync(customer.Id);
        return _mapper.Map<List<OrderDto>>(orders);
    }
}
