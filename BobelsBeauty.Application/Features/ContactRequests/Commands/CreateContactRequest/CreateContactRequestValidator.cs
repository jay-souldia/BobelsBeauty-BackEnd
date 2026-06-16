using FluentValidation;

namespace BobelsBeauty.Application.Features.ContactRequests.Commands.CreateContactRequest;

public class CreateContactRequestValidator : AbstractValidator<CreateContactRequestCommand>
{
    public CreateContactRequestValidator()
    {
        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().WithMessage("Le prénom est obligatoire.")
            .MaximumLength(100).WithMessage("Le prénom ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().WithMessage("Le nom de famille est obligatoire.")
            .MaximumLength(100).WithMessage("Le nom de famille ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage("L'adresse e-mail est obligatoire.")
            .EmailAddress().WithMessage("L'adresse e-mail n'est pas valide.");

        RuleFor(x => x.Dto.Subject)
            .NotEmpty().WithMessage("Le sujet est obligatoire.")
            .MaximumLength(200).WithMessage("Le sujet ne peut pas dépasser 200 caractères.");

        RuleFor(x => x.Dto.Message)
            .NotEmpty().WithMessage("Le message est obligatoire.");
    }
}
