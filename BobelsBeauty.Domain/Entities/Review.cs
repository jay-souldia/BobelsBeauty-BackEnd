using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

public class Review : BaseEntity
{
    public Guid CustomerId { get; set; }
    public ReviewEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public Guid? AppointmentId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    public string? AdminResponse { get; set; }

    public Customer Customer { get; set; } = null!;
}
