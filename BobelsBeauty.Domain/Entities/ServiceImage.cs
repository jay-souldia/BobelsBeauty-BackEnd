using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class ServiceImage : BaseEntity
{
    public Guid ServiceId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }

    public Service Service { get; set; } = null!;
}
