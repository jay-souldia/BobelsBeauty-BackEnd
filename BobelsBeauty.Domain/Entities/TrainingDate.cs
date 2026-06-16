using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class TrainingDate : BaseEntity
{
    public Guid TrainingId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AvailableSpots { get; set; }
    public bool IsActive { get; set; } = true;

    public Training Training { get; set; } = null!;
    public ICollection<TrainingRequest> TrainingRequests { get; set; } = new List<TrainingRequest>();
}
