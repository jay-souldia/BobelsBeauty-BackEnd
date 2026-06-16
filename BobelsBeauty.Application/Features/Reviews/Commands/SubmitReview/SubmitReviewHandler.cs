using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Review;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Commands.SubmitReview;

public class SubmitReviewHandler : IRequestHandler<SubmitReviewCommand, ReviewDto>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public SubmitReviewHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ReviewDto> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var review = new Review
        {
            CustomerId = dto.CustomerId,
            EntityType = dto.EntityType,
            EntityId = dto.EntityId,
            AppointmentId = dto.AppointmentId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            Status = ReviewStatus.Pending
        };

        var created = await _repository.AddAsync(review);
        return _mapper.Map<ReviewDto>(created);
    }
}
