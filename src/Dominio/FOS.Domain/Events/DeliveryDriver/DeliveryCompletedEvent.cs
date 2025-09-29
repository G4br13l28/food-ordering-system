using FOS.Domain.Commons;

namespace FOS.Domain.Events.DeliveryDriver;

public class DeliveryCompletedEvent : BaseEvent
{
    public Guid DriverId { get; }
    public string DriverName { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string DeliveryAddress { get; }
    public DateTime StartedAt { get; }
    public DateTime CompletedAt { get; }
    public TimeSpan DeliveryDuration { get; }
    public string CustomerInfo { get; }
    public decimal OrderTotal { get; }
    public string? DeliveryNotes { get; }
    public int? CustomerRating { get; }

    public DeliveryCompletedEvent(
        Guid driverId,
        string driverName,
        Guid orderId,
        string orderNumber,
        string deliveryAddress,
        DateTime startedAt,
        DateTime completedAt,
        string customerInfo,
        decimal orderTotal,
        string? deliveryNotes = null,
        int? customerRating = null)
    {
        DriverId = driverId;
        DriverName = driverName;
        OrderId = orderId;
        OrderNumber = orderNumber;
        DeliveryAddress = deliveryAddress;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        DeliveryDuration = completedAt - startedAt;
        CustomerInfo = customerInfo;
        OrderTotal = orderTotal;
        DeliveryNotes = deliveryNotes;
        CustomerRating = customerRating;
    }

    public bool WasOnTime(DateTime? estimatedTime) =>
        estimatedTime.HasValue && CompletedAt <= estimatedTime.Value;

    public bool HasCustomerRating => CustomerRating.HasValue;
}