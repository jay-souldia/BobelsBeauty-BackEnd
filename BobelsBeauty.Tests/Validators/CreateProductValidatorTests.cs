using BobelsBeauty.Application.DTOs.Product;
using BobelsBeauty.Application.Features.Products.Commands.CreateProduct;
using FluentAssertions;

namespace BobelsBeauty.Tests.Validators;

public class CreateProductValidatorTests
{
    private readonly CreateProductValidator _validator = new();

    private static CreateProductCommand ValidCommand() => new(new CreateProductDto
    {
        Name              = "Huile argan",
        Price             = 19.99m,
        ProductCategoryId = Guid.NewGuid(),
        StockQuantity     = 10
    });

    // ── Cas valide ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_ValidCommand_PassesValidation()
    {
        var result = await _validator.ValidateAsync(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    // ── Nom du produit ───────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_EmptyName_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.Name = "";

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.Name"
                                         && e.ErrorMessage == "Le nom du produit est obligatoire.");
    }

    [Fact]
    public async Task Validate_NullName_FailsValidation()
    {
        var cmd = ValidCommand();
        cmd.Dto.Name = null!;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
    }

    // ── Prix ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_NegativePrice_FailsWithExpectedMessage()
    {
        var cmd = ValidCommand();
        cmd.Dto.Price = -0.01m;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dto.Price"
                                         && e.ErrorMessage == "Le prix doit être supérieur ou égal à 0.");
    }

    [Fact]
    public async Task Validate_ZeroPrice_PassesValidation()
    {
        var cmd = ValidCommand();
        cmd.Dto.Price = 0m;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_PositivePrice_PassesValidation()
    {
        var cmd = ValidCommand();
        cmd.Dto.Price = 49.99m;

        var result = await _validator.ValidateAsync(cmd);

        result.IsValid.Should().BeTrue();
    }
}
