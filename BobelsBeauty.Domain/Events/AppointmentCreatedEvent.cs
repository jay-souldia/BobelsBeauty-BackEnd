using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Events;

public record AppointmentCreatedEvent(Guid AppointmentId, string CustomerEmail, string ServiceName, DateTime AppointmentDate) : IDomainEvent;
