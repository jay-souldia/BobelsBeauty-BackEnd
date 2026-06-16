using FluentValidation;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;

public class UpdateServiceCategoryValidator : AbstractValidator<UpdateServiceCategoryCommand>
{
    public UpdateServiceCategoryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("L'identifiant de la catégorie est obligatoire.");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Le nom de la catégorie est obligatoire.")
            .MaximumLength(100).WithMessage("Le nom de la catégorie ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("La description ne peut pas dépasser 500 caractères.");
    }
}
