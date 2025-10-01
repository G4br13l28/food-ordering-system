using FOS.Domain.Commons;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Enums;
using FOS.Domain.OrderAggregate.Entities;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.Enums;

namespace FOS.Domain.OrderAggregate;

public class Order : BaseAuditableEntity
{
    public OrderId Id { get; private set; }
    public string OrderNumber { get; private set; }
    public CustomerId? CustomerId { get; private set; }
    public RestaurantId? RestaurantId { get; private set; }
    public DeliveryDriverId? DeliveryDriverId { get; private set; }
    public string CustomerName { get; private set; }
    public string? CustomerPhone { get; private set; }
    public string? CustomerEmail { get; private set; }
    public OrderType OrderType { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? DeliveryAddress { get; private set; }
    public DateTime? EstimatedDeliveryTime { get; private set; }
    public DateTime? DeliveryTime { get; private set; }
    public string? Notes { get; private set; }
    public string? CancellationReason { get; private set; }

    private readonly List<OrderItem> _orderItems = new();
    public IReadOnlyList<OrderItem> OrderItems => _orderItems.AsReadOnly();

    private Order() { }

    public static Order Create(
        string customerName,
        OrderType orderType,
        string? customerPhone = null,
        string? customerEmail = null,
        CustomerId? customerId = null,
        RestaurantId? restaurantId = null)
    {
        return new Order
        {
            Id = OrderId.NewOrderId(),
            OrderNumber = GenerateOrderNumber(),
            CustomerName = customerName,
            CustomerPhone = customerPhone,
            CustomerEmail = customerEmail,
            CustomerId = customerId,
            RestaurantId = restaurantId,
            OrderType = orderType,
            Status = OrderStatus.Pending,
            TotalAmount = 0
        };
    }

    public void AddOrderItem(MenuItemId menuItemId, string itemName, decimal unitPrice, int quantity, string? specialInstructions = null)
    {
        var orderItem = OrderItem.Create(menuItemId, itemName, unitPrice, quantity, specialInstructions);
        _orderItems.Add(orderItem);
        CalculateTotalAmount();
    }

    public void RemoveOrderItem(MenuItemId menuItemId)
    {
        var item = _orderItems.FirstOrDefault(x => x.MenuItemId == menuItemId);
        if (item != null)
        {
            _orderItems.Remove(item);
            CalculateTotalAmount();
        }
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        Status = newStatus;
    }

    public void AssignDeliveryDriver(DeliveryDriverId deliveryDriverId)
    {
        if (Status != OrderStatus.Ready)
            throw new InvalidOperationException("Can only assign driver to ready orders");

        DeliveryDriverId = deliveryDriverId;
        Status = OrderStatus.OutForDelivery;
    }

    public void SetDeliveryAddress(string address)
    {
        if (OrderType != OrderType.Delivery)
            throw new InvalidOperationException("Cannot set delivery address for non-delivery orders");
        DeliveryAddress = address;
    }

    public void SetDeliveryDetails(string address, DateTime estimatedDeliveryTime)
    {
        DeliveryAddress = address;
        EstimatedDeliveryTime = estimatedDeliveryTime;
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
            throw new InvalidOperationException($"Cannot cancel order with status {Status}");

        Status = OrderStatus.Cancelled;
        CancellationReason = reason;
    }

    public void MarkAsDelivered()
    {
        if (Status != OrderStatus.OutForDelivery)
            throw new InvalidOperationException("Can only mark out-for-delivery orders as delivered");

        Status = OrderStatus.Delivered;
        DeliveryTime = DateTime.UtcNow;
    }

    public void ConfirmOrder()
    {
        if (_orderItems.Count == 0)
            throw new InvalidOperationException("Cannot confirm order without items");

        Status = OrderStatus.Confirmed;
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    private void CalculateTotalAmount()
    {
        TotalAmount = _orderItems.Sum(x => x.TotalPrice);
    }
}