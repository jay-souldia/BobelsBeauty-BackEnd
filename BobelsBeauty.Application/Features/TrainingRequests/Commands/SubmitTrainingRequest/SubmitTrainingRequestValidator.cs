using FluentValidation;

namespace BobelsBeauty.Application.Features.TrainingRequests.Commands.SubmitTrainingRequest;

public class SubmitTrainingRequestValidator : AbstractValidator<SubmitTrainingRequestCommand>
{
    public SubmitTrainingRequestValidator()
    {
        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().WithMessage("Le prénom est obligatoire.");

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().WithMessage("Le nom de famille est obligatoire.");

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage("L'adresse e-mail est obligatoire.")
            .EmailAddress().WithMessage("L'adresse e-mail n'est pas valide.");

        RuleFor(x => x.Dto.PhoneNumber)
            .NotEmpty().WithMessage("Le numéro de téléphone est obligatoire.");
    }
}
