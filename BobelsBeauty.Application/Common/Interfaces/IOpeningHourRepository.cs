using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IOpeningHourRepository
{
    Task<IEnumerable<OpeningHour>> GetAllAsync();
    Task<OpeningHour?> GetByDayOfWeekAsync(int dayOfWeek);
    Task UpdateAsync(OpeningHour openingHour);
    Task UpdateAllAsync(IEnumerable<OpeningHour> openingHours);
}
