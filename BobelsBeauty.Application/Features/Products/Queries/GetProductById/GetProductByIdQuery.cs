using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Product;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IQuery<ProductDto?>;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductByIdHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(request.Id);
        return product is null ? null : _mapper.Map<ProductDto>(product);
    }
}
