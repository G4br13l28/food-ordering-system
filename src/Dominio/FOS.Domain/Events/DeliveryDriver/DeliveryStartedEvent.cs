using FOS.Domain.Commons;

namespace FOS.Domain.Events.DeliveryDriver;

public class DeliveryStartedEvent : BaseEvent
{
    public Guid DriverId { get; }
    public string DriverName { get; }
    public string DriverPhone { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string DeliveryAddress { get; }
    public DateTime StartedAt { get; }
    public DateTime? EstimatedDeliveryTime { get; }
    public string CustomerInfo { get; }
    public decimal OrderTotal { get; }

    public DeliveryStartedEvent(
        Guid driverId,
        string driverName,
        string driverPhone,
        Guid orderId,
        string orderNumber,
        string deliveryAddress,
        DateTime startedAt,
        DateTime? estimatedDeliveryTime,
        string customerInfo,
        decimal orderTotal)
    {
        DriverId = driverId;
        DriverName = driverName;
        DriverPhone = driverPhone;
        OrderId = orderId;
        OrderNumber = orderNumber;
        DeliveryAddress = deliveryAddress;
        StartedAt = startedAt;
        EstimatedDeliveryTime = estimatedDeliveryTime;
        CustomerInfo = customerInfo;
        OrderTotal = orderTotal;
    }
}