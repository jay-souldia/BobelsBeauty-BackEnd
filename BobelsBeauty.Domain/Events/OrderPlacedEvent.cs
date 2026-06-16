using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Events;

public record OrderPlacedEvent(Guid OrderId, string CustomerEmail, string OrderNumber, decimal TotalAmount) : IDomainEvent;
