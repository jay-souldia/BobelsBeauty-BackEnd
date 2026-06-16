using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Review;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetPendingReviews;

public class GetPendingReviewsHandler : IRequestHandler<GetPendingReviewsQuery, IEnumerable<ReviewDto>>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public GetPendingReviewsHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ReviewDto>> Handle(GetPendingReviewsQuery request, CancellationToken cancellationToken)
    {
        var reviews = await _repository.GetPendingAsync();
        return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
    }
}
