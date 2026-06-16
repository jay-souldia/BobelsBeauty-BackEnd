using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Review;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetApprovedReviews;

public class GetApprovedReviewsHandler : IRequestHandler<GetApprovedReviewsQuery, IEnumerable<ReviewDto>>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public GetApprovedReviewsHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ReviewDto>> Handle(GetApprovedReviewsQuery request, CancellationToken cancellationToken)
    {
        var reviews = await _repository.GetApprovedAsync();
        return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
    }
}
