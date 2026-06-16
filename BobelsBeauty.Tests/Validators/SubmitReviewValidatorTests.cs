using BobelsBeauty.Application.DTOs.Review;
using BobelsBeauty.Application.Features.Reviews.Commands.SubmitReview;
using BobelsBeauty.Domain.Enums;
using FluentAssertions;

namespace BobelsBeauty.Tests.Validators;

public class SubmitReviewValidatorTests
{
    private readonly SubmitReviewValidator _validator = new();

    private static SubmitReviewCommand ValidCommand() => new(new CreateReviewDto
    {
        CustomerId = Guid.NewGuid(),
        EntityId   = Guid.NewGuid(),
        EntityType = ReviewEntityType.Service,
        Rating     = 4,
        Comment    = "Très bien !"
    });

    // ── Cas valide ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_ValidCommand_PassesValidation()
    {
        var result = await _validator.ValidateAsync(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    // ── CustomerId ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyCustomerId_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.CustomerId = Guid.Empty;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.CustomerId"
                                         && e.ErrorMessage == "L'identifiant du client est obligatoire.");
    }

    // ── EntityId ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyEntityId_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.EntityId = Guid.Empty;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.EntityId"
                                         && e.ErrorMessage == "L'identifiant de l'entité est obligatoire.");
    }

    // ── Note (Rating) ─────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public async Task Validate_RatingOutOfRange_FailsWithExpectedMessage(int rating)
    {
        var cmd = ValidCommand();
        cmd.Dto.Rating = rating;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.Rating"
                                         && e.ErrorMessage == "La note doit être comprise entre 1 et 5.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public async Task Validate_ValidRating_PassesValidation(int rating)
    {
        var cmd = ValidCommand();
        cmd.Dto.Rating = rating;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeTrue();
    }

    // ── Commentaire ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_CommentExceeds1000Chars_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.Comment = new string('x', 1001);

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.Comment"
                                         && e.ErrorMessage.Contains("1000"));
    }

    [Fact]
    public async Task Validate_NullComment_PassesValidation()
    {
        var cmd = ValidCommand();
        cmd.Dto.Comment = null;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeTrue();
    }
}
