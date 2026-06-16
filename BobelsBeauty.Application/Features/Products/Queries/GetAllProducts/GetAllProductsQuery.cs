using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Product;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Products.Queries.GetAllProducts;

public record GetAllProductsQuery(bool ActiveOnly = true) : IQuery<List<ProductDto>>;

public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetAllProductsHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = request.ActiveOnly
            ? await _productRepository.GetActiveProductsAsync()
            : await _productRepository.GetAllAsync();
        return _mapper.Map<List<ProductDto>>(products);
    }
}
