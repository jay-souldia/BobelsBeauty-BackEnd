using BobelsBeauty.Application.Common.Interfaces;
using FluentValidation;

namespace BobelsBeauty.Application.Features.Employees.Commands.UpdateEmployee;

public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeValidator(IEmployeeRepository repository)
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("L'identifiant de l'employé est obligatoire.")
            .MustAsync(async (id, ct) => await repository.ExistsAsync(id))
            .WithMessage("L'employé spécifié n'existe pas.");

        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().WithMessage("Le prénom est obligatoire.")
            .MaximumLength(100).WithMessage("Le prénom ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().WithMessage("Le nom est obligatoire.")
            .MaximumLength(100).WithMessage("Le nom ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.Dto.Position)
            .NotEmpty().WithMessage("Le poste est obligatoire.")
            .MaximumLength(150).WithMessage("Le poste ne peut pas dépasser 150 caractères.");

        RuleFor(x => x.Dto.Email)
            .EmailAddress().WithMessage("L'adresse email est invalide.")
            .MaximumLength(200).WithMessage("L'email ne peut pas dépasser 200 caractères.")
            .MustAsync(async (cmd, email, ct) => !await repository.ExistsWithEmailAsync(email!, cmd.Id))
            .WithMessage(x => $"Un autre employé avec l'email \"{x.Dto.Email}\" existe déjà.")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.Email));

        RuleFor(x => x.Dto.PhoneNumber)
            .MaximumLength(20).WithMessage("Le numéro de téléphone ne peut pas dépasser 20 caractères.")
            .When(x => x.Dto.PhoneNumber is not null);

        RuleFor(x => x.Dto.Bio)
            .MaximumLength(1000).WithMessage("La biographie ne peut pas dépasser 1000 caractères.")
            .When(x => x.Dto.Bio is not null);

        RuleFor(x => x.Dto.ImageUrl)
            .MaximumLength(500).WithMessage("L'URL de l'image ne peut pas dépasser 500 caractères.")
            .When(x => x.Dto.ImageUrl is not null);
    }
}
