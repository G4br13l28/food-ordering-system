using FOS.Domain.Commons;
using FOS.Domain.Enums;

namespace FOS.Domain.Events.Order;

public class OrderConfirmedEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string CustomerName { get; }
    public string? CustomerEmail { get; }
    public string? CustomerPhone { get; }
    public OrderType OrderType { get; }
    public decimal TotalAmount { get; }
    public int ItemCount { get; }
    public Guid? RestaurantId { get; }
    public string? RestaurantName { get; }
    public DateTime? EstimatedReadyTime { get; }

    public OrderConfirmedEvent(
        Guid orderId,
        string orderNumber,
        string customerName,
        string? customerEmail,
        string? customerPhone,
        OrderType orderType,
        decimal totalAmount,
        int itemCount,
        Guid? restaurantId,
        string? restaurantName,
        DateTime? estimatedReadyTime)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        CustomerPhone = customerPhone;
        OrderType = orderType;
        TotalAmount = totalAmount;
        ItemCount = itemCount;
        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        EstimatedReadyTime = estimatedReadyTime;
    }

    public bool IsDelivery => OrderType == OrderType.Delivery;
    public bool IsPickup => OrderType == OrderType.Pickup;
}