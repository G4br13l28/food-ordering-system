using FOS.Domain.Commons;

namespace FOS.Domain.Events.Order;

public class OrderUpdateEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string PreviousStatus { get; }
    public string NewStatus { get; }

    public OrderUpdateEvent(Guid orderId, string orderNumber, string previousStatus, string newStatus)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
    }
}