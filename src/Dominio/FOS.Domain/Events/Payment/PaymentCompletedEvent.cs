using FOS.Domain.Commons;
using FOS.Domain.PaymentAggregate.Enums;

namespace FOS.Domain.Events.Payment;

public class PaymentCompletedEvent : BaseEvent
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public PaymentMethod PaymentMethod { get; }
    public decimal Amount { get; }
    public string PaymentGateway { get; }
    public string TransactionId { get; }
    public DateTime ProcessedAt { get; }
    public string CustomerInfo { get; }

    public PaymentCompletedEvent(
        Guid paymentId,
        Guid orderId,
        string orderNumber,
        PaymentMethod paymentMethod,
        decimal amount,
        string paymentGateway,
        string transactionId,
        DateTime processedAt,
        string customerInfo)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        OrderNumber = orderNumber;
        PaymentMethod = paymentMethod;
        Amount = amount;
        PaymentGateway = paymentGateway;
        TransactionId = transactionId;
        ProcessedAt = processedAt;
        CustomerInfo = customerInfo;
    }
}