using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Events;

public record TrainingRequestCreatedEvent(Guid TrainingRequestId, string CustomerEmail, string TrainingName) : IDomainEvent;
