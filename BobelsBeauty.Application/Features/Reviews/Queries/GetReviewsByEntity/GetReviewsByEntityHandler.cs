using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Review;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetReviewsByEntity;

public class GetReviewsByEntityHandler : IRequestHandler<GetReviewsByEntityQuery, IEnumerable<ReviewDto>>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public GetReviewsByEntityHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ReviewDto>> Handle(GetReviewsByEntityQuery request, CancellationToken cancellationToken)
    {
        var reviews = await _repository.GetByEntityAsync(request.EntityType, request.EntityId);
        return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
    }
}
