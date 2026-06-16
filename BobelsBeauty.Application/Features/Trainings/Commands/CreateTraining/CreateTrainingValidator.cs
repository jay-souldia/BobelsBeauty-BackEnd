using BobelsBeauty.Application.Common.Interfaces;
using FluentValidation;

namespace BobelsBeauty.Application.Features.Trainings.Commands.CreateTraining;

public class CreateTrainingValidator : AbstractValidator<CreateTrainingCommand>
{
    public CreateTrainingValidator(ITrainingRepository repository)
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Le nom est obligatoire.")
            .MaximumLength(200).WithMessage("Le nom ne peut pas dépasser 200 caractères.")
            .MustAsync(async (name, ct) => !await repository.ExistsWithNameAsync(name))
            .WithMessage(x => $"Une formation avec le nom \"{x.Dto.Name}\" existe déjà.");
    }
}
