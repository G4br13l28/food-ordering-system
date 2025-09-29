using FOS.Domain.Commons;

namespace FOS.Domain.Events.Order;

public class OrderDeliveredEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string CustomerName { get; }
    public string DeliveryAddress { get; }
    public Guid? DriverId { get; }
    public string? DriverName { get; }
    public decimal TotalAmount { get; }
    public DateTime DeliveredAt { get; }
    public DateTime OrderCreatedAt { get; }
    public TimeSpan TotalFulfillmentTime { get; }
    public string? DeliveryNotes { get; }

    public OrderDeliveredEvent(
        Guid orderId,
        string orderNumber,
        string customerName,
        string deliveryAddress,
        Guid? driverId,
        string? driverName,
        decimal totalAmount,
        DateTime deliveredAt,
        DateTime orderCreatedAt,
        string? deliveryNotes = null)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        CustomerName = customerName;
        DeliveryAddress = deliveryAddress;
        DriverId = driverId;
        DriverName = driverName;
        TotalAmount = totalAmount;
        DeliveredAt = deliveredAt;
        OrderCreatedAt = orderCreatedAt;
        TotalFulfillmentTime = deliveredAt - orderCreatedAt;
        DeliveryNotes = deliveryNotes;
    }
}