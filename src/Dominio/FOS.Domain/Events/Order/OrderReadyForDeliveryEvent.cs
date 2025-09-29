using FOS.Domain.Commons;

namespace FOS.Domain.Events.Order;

public class OrderReadyForDeliveryEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string CustomerName { get; }
    public string? CustomerPhone { get; }
    public string DeliveryAddress { get; }
    public Guid? RestaurantId { get; }
    public string? RestaurantName { get; }
    public decimal TotalAmount { get; }
    public DateTime ReadyAt { get; }
    public DateTime? EstimatedDeliveryTime { get; }
    public bool RequiresDriverAssignment { get; }

    public OrderReadyForDeliveryEvent(
        Guid orderId,
        string orderNumber,
        string customerName,
        string? customerPhone,
        string deliveryAddress,
        Guid? restaurantId,
        string? restaurantName,
        decimal totalAmount,
        DateTime readyAt,
        DateTime? estimatedDeliveryTime,
        bool requiresDriverAssignment = true)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        CustomerName = customerName;
        CustomerPhone = customerPhone;
        DeliveryAddress = deliveryAddress;
        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        TotalAmount = totalAmount;
        ReadyAt = readyAt;
        EstimatedDeliveryTime = estimatedDeliveryTime;
        RequiresDriverAssignment = requiresDriverAssignment;
    }
}