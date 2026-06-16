using BobelsBeauty.Application.Common.Interfaces;
using FluentValidation;

namespace BobelsBeauty.Application.Features.Services.Commands.CreateService;

public class CreateServiceValidator : AbstractValidator<CreateServiceCommand>
{
    public CreateServiceValidator(IServiceRepository repository)
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Le nom du service est obligatoire.")
            .MaximumLength(100).WithMessage("Le nom du service ne peut pas dépasser 100 caractères.")
            .MustAsync(async (name, ct) => !await repository.ExistsWithNameAsync(name))
            .WithMessage(x => $"Un service avec le nom \"{x.Dto.Name}\" existe déjà.");

        RuleFor(x => x.Dto.Price)
            .GreaterThan(0).WithMessage("Le prix doit être supérieur à 0.");

        RuleFor(x => x.Dto.DurationMinutes)
            .GreaterThan(0).WithMessage("La durée doit être supérieure à 0 minutes.");

        RuleFor(x => x.Dto.ServiceCategoryId)
            .NotEmpty().WithMessage("La catégorie de service est obligatoire.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("La description ne peut pas dépasser 500 caractères.");

        RuleFor(x => x.Dto.ImageUrl)
            .MaximumLength(500).WithMessage("L'URL de l'image ne peut pas dépasser 500 caractères.")
            .When(x => x.Dto.ImageUrl is not null);
    }
}
