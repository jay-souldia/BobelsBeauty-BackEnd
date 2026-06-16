using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Events;

public record ContactRequestCreatedEvent(Guid ContactRequestId, string Email, string Subject) : IDomainEvent;
