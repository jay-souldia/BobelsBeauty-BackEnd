using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class OpeningHour : BaseIntEntity
{
    public int DayOfWeek { get; set; }
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public bool IsClosed { get; set; }
}
