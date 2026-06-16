using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Events;

public record AppointmentStatusChangedEvent(Guid AppointmentId, string CustomerEmail, AppointmentStatus NewStatus) : IDomainEvent;
