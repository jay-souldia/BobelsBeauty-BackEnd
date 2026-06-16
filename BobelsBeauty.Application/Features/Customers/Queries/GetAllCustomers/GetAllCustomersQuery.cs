using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Customer;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BobelsBeauty.Application.Features.Customers.Queries.GetAllCustomers;

public record GetAllCustomersQuery() : IQuery<List<CustomerDto>>;

public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, List<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public GetAllCustomersHandler(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<List<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        // Projection SQL directe vers DTO : les compteurs (RDV, commandes) deviennent
        // des sous-requêtes COUNT au lieu de charger toutes les collections.
        return await _customerRepository.Query()
            .OrderByDescending(c => c.CreatedAt)
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
