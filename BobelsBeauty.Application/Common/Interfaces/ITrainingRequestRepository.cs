using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface ITrainingRequestRepository : IGenericRepository<TrainingRequest>
{
    Task<IEnumerable<TrainingRequest>> GetByTrainingAsync(Guid trainingId);
    Task<IEnumerable<TrainingRequest>> GetAllWithDetailsAsync();
}
