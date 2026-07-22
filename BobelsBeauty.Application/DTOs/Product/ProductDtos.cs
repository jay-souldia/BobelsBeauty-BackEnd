namespace BobelsBeauty.Application.DTOs.Product;

public class ProductDto
{
    public Guid Id { get; set; }
    public Guid ProductCategoryId { get; set; }
    public string ProductCategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? UsageInstructions { get; set; }
    public string? Composition { get; set; }
    public string? UsagePrecautions { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
    public List<ProductImageDto> Images { get; set; } = new();
}

public class ProductImageDto
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreateProductDto
{
    public Guid ProductCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? UsageInstructions { get; set; }
    public string? Composition { get; set; }
    public string? UsagePrecautions { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

public class UpdateProductDto
{
    public Guid ProductCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? UsageInstructions { get; set; }
    public string? Composition { get; set; }
    public string? UsagePrecautions { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
}
