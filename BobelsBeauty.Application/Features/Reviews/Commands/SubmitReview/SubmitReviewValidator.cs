using FluentValidation;

namespace BobelsBeauty.Application.Features.Reviews.Commands.SubmitReview;

public class SubmitReviewValidator : AbstractValidator<SubmitReviewCommand>
{
    public SubmitReviewValidator()
    {
        RuleFor(x => x.Dto.CustomerId)
            .NotEmpty().WithMessage("L'identifiant du client est obligatoire.");

        RuleFor(x => x.Dto.EntityId)
            .NotEmpty().WithMessage("L'identifiant de l'entité est obligatoire.");

        RuleFor(x => x.Dto.Rating)
            .InclusiveBetween(1, 5).WithMessage("La note doit être comprise entre 1 et 5.");

        RuleFor(x => x.Dto.Comment)
            .MaximumLength(1000).WithMessage("Le commentaire ne peut pas dépasser 1000 caractères.");
    }
}
