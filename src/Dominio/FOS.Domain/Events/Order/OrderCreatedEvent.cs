using FOS.Domain.Commons;
using FOS.Domain.Enums;

namespace FOS.Domain.Events.Order;

public class OrderCreatedEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string CustomerName { get; }
    public OrderType OrderType { get; }
    public decimal TotalAmount { get; }
    public IReadOnlyCollection<OrderItemEventData> OrderItems { get; }

    public OrderCreatedEvent(Guid orderId, string orderNumber, string customerName, OrderType orderType, decimal totalAmount, IEnumerable<OrderItemEventData> orderItems)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        CustomerName = customerName;
        OrderType = orderType;
        TotalAmount = totalAmount;
        OrderItems = orderItems.ToList().AsReadOnly();
    }
}

public class OrderItemEventData
{
    public Guid MenuItemId { get; }
    public string ItemName { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }
    public decimal TotalPrice { get; }

    public OrderItemEventData(Guid menuItemId, string itemName, decimal unitPrice, int quantity, decimal totalPrice)
    {
        MenuItemId = menuItemId;
        ItemName = itemName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        TotalPrice = totalPrice;
    }
}