using FOS.Domain.Commons;

namespace FOS.Domain.Events.Order;

public class OrderReadyForPickupEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string CustomerName { get; }
    public string? CustomerPhone { get; }
    public string? CustomerEmail { get; }
    public Guid? RestaurantId { get; }
    public string? RestaurantName { get; }
    public decimal TotalAmount { get; }
    public DateTime ReadyAt { get; }
    public TimeSpan PreparationTime { get; }

    public OrderReadyForPickupEvent(
        Guid orderId,
        string orderNumber,
        string customerName,
        string? customerPhone,
        string? customerEmail,
        Guid? restaurantId,
        string? restaurantName,
        decimal totalAmount,
        DateTime readyAt,
        DateTime orderCreatedAt)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        CustomerName = customerName;
        CustomerPhone = customerPhone;
        CustomerEmail = customerEmail;
        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        TotalAmount = totalAmount;
        ReadyAt = readyAt;
        PreparationTime = readyAt - orderCreatedAt;
    }
}