using FluentValidation;

namespace BobelsBeauty.Application.Features.BlockedSlots.Commands.CreateBlockedSlot;

public class CreateBlockedSlotValidator : AbstractValidator<CreateBlockedSlotCommand>
{
    public CreateBlockedSlotValidator()
    {
        RuleFor(x => x.Dto.StartDateTime)
            .NotEmpty().WithMessage("La date de début est obligatoire.")
            .GreaterThanOrEqualTo(DateTime.UtcNow).WithMessage("La date de début doit être dans le futur.");

        RuleFor(x => x.Dto.EndDateTime)
            .NotEmpty().WithMessage("La date de fin est obligatoire.")
            .GreaterThan(x => x.Dto.StartDateTime).WithMessage("La date de fin doit être postérieure à la date de début.");
    }
}
