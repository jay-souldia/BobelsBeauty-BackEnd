using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

public class Training : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Programme { get; set; }
    public TrainingType Type { get; set; }
    public int? DurationHours { get; set; }
    public decimal? Price { get; set; }
    public string? Prerequisites { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<TrainingDate> TrainingDates { get; set; } = new List<TrainingDate>();
    public ICollection<TrainingRequest> TrainingRequests { get; set; } = new List<TrainingRequest>();
}
