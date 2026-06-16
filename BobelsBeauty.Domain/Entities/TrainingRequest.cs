using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

public class TrainingRequest : BaseEntity
{
    public Guid TrainingId { get; set; }
    public Guid? TrainingDateId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Message { get; set; }
    public TrainingRequestStatus Status { get; set; } = TrainingRequestStatus.Received;
    public string? AdminResponse { get; set; }

    public Training Training { get; set; } = null!;
    public TrainingDate? TrainingDate { get; set; }
}
