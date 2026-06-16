using FluentValidation;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CreateAppointment;

public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentCommand>
{
    public CreateAppointmentValidator()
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

        RuleFor(x => x.Dto.ServiceId)
            .NotEmpty().WithMessage("Le service est obligatoire.");

        RuleFor(x => x.Dto.AppointmentDate)
            .Must(date => date > DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("La date du rendez-vous doit être dans le futur.");

        RuleFor(x => x.Dto.PhoneNumber)
            .MaximumLength(20).WithMessage("Le numéro de téléphone ne peut pas dépasser 20 caractères.");
    }
}
