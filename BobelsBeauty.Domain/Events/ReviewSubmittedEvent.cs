using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Events;

public record ReviewSubmittedEvent(Guid ReviewId, string EntityName, int Rating) : IDomainEvent;
