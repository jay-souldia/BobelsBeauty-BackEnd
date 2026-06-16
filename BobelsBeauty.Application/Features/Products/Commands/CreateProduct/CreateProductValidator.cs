using FluentValidation;

namespace BobelsBeauty.Application.Features.Products.Commands.CreateProduct;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Le nom du produit est obligatoire.");

        RuleFor(x => x.Dto.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Le prix doit être supérieur ou égal à 0.");
    }
}
