using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class GiftCard : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}
