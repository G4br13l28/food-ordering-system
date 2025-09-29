using FOS.Domain.Commons;
using FOS.Domain.DeliveryDriverAggregate.Enums;

namespace FOS.Domain.Events.DeliveryDriver;

public class DriverStatusChangedEvent : BaseEvent
{
    public Guid DriverId { get; }
    public string DriverName { get; }
    public string DriverPhone { get; }
    public DriverStatus PreviousStatus { get; }
    public DriverStatus NewStatus { get; }
    public string Reason { get; }
    public string? ChangedBy { get; }
    public Guid? RelatedOrderId { get; }

    public DriverStatusChangedEvent(
        Guid driverId,
        string driverName,
        string driverPhone,
        DriverStatus previousStatus,
        DriverStatus newStatus,
        string reason,
        string? changedBy,
        Guid? relatedOrderId = null)
    {
        DriverId = driverId;
        DriverName = driverName;
        DriverPhone = driverPhone;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        Reason = reason;
        ChangedBy = changedBy;
        RelatedOrderId = relatedOrderId;
    }

    public bool BecameAvailable => NewStatus == DriverStatus.Available;
    public bool BecameBusy => NewStatus == DriverStatus.Busy;
    public bool WentOffline => NewStatus == DriverStatus.Offline;
}