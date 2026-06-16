using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }

    public Product Product { get; set; } = null!;
}
