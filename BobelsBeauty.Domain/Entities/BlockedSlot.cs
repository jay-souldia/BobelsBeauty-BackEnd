using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class BlockedSlot : BaseEntity
{
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string? Reason { get; set; }
}
