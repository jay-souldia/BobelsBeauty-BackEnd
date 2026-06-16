using BobelsBeauty.Application.DTOs.Appointment;
using BobelsBeauty.Application.Features.Appointments.Commands.CreateAppointment;
using FluentAssertions;

namespace BobelsBeauty.Tests.Validators;

public class CreateAppointmentValidatorTests
{
    private readonly CreateAppointmentValidator _validator = new();

    private static CreateAppointmentCommand ValidCommand() => new(new CreateAppointmentDto
    {
        FirstName       = "Alice",
        LastName        = "Dupont",
        Email           = "alice@example.com",
        ServiceId       = Guid.NewGuid(),
        AppointmentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
        PhoneNumber     = "0601020304",
        PaymentIntentId = "pi_test_123",
        AmountPaid      = 30m
    });

    // ── Cas valide ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_ValidCommand_PassesValidation()
    {
        var result = await _validator.ValidateAsync(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    // ── Prénom ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyFirstName_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.FirstName = "";

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.FirstName"
                                         && e.ErrorMessage == "Le prénom est obligatoire.");
    }

    [Fact]
    public async Task Validate_FirstNameExceeds100Chars_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.FirstName = new string('A', 101);

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.FirstName"
                                         && e.ErrorMessage.Contains("100"));
    }

    // ── Nom de famille ───────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyLastName_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.LastName = "";

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.LastName"
                                         && e.ErrorMessage == "Le nom de famille est obligatoire.");
    }

    // ── Email ────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyEmail_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.Email = "";

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.Email"
                                         && e.ErrorMessage == "L'adresse e-mail est obligatoire.");
    }

    [Fact]
    public async Task Validate_InvalidEmailFormat_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.Email = "not_an_email";

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.Email"
                                         && e.ErrorMessage == "L'adresse e-mail n'est pas valide.");
    }

    // ── ServiceId ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyServiceId_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.ServiceId = Guid.Empty;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.ServiceId"
                                         && e.ErrorMessage == "Le service est obligatoire.");
    }

    // ── Date du rendez-vous ──────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_PastAppointmentDate_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.AppointmentDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.AppointmentDate"
                                         && e.ErrorMessage.Contains("futur"));
    }

    [Fact]
    public async Task Validate_TodayAppointmentDate_FailsValidation()
    {
        var cmd = ValidCommand();
        cmd.Dto.AppointmentDate = DateOnly.FromDateTime(DateTime.UtcNow);

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
    }

    // ── Numéro de téléphone ──────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_PhoneNumberExceeds20Chars_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.PhoneNumber = new string('0', 21);

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.PhoneNumber"
                                         && e.ErrorMessage.Contains("20"));
    }

    [Fact]
    public async Task Validate_EmptyPhoneNumber_PassesValidation()
    {
        var cmd = ValidCommand();
        cmd.Dto.PhoneNumber = "";

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeTrue();
    }
}
