using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class Product : BaseEntity
{
    public Guid ProductCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? UsageInstructions { get; set; }
    public string? Composition { get; set; }
    public string? UsagePrecautions { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;

    public ProductCategory ProductCategory { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}
