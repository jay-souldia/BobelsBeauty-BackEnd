using BobelsBeauty.Application.Common.Interfaces;
using FluentValidation;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.CreateServiceCategory;

public class CreateServiceCategoryValidator : AbstractValidator<CreateServiceCategoryCommand>
{
    public CreateServiceCategoryValidator(IServiceCategoryRepository repository)
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Le nom de la catégorie est obligatoire.")
            .MaximumLength(100).WithMessage("Le nom de la catégorie ne peut pas dépasser 100 caractères.")
            .MustAsync(async (name, ct) => !await repository.ExistsWithNameAsync(name))
            .WithMessage(x => $"Une catégorie avec le nom \"{x.Dto.Name}\" existe déjà.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("La description ne peut pas dépasser 500 caractères.");
    }
}
