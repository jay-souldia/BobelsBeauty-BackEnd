using FluentValidation;

namespace BobelsBeauty.Application.Features.GiftCards.Commands.CreateGiftCard;

public class CreateGiftCardValidator : AbstractValidator<CreateGiftCardCommand>
{
    public CreateGiftCardValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Le nom de la carte cadeau est obligatoire.");

        RuleFor(x => x.Dto.Price)
            .GreaterThan(0).WithMessage("Le prix doit être supérieur à 0.");
    }
}
