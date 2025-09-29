using FOS.Domain.Commons;

namespace FOS.Domain.Events.Order;

public class OrderCancelEvent : BaseEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string CancellationReason { get; }

    public OrderCancelEvent(Guid orderId, string orderNumber, string cancellationReason)
    {
        OrderId = orderId;
        OrderNumber = orderNumber;
        CancellationReason = cancellationReason;
    }
}