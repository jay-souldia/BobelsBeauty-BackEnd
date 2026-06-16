using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Customer;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(Guid Id) : IQuery<CustomerDto?>;

public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public GetCustomerByIdHandler(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdWithDetailsAsync(request.Id);
        return customer is null ? null : _mapper.Map<CustomerDto>(customer);
    }
}
