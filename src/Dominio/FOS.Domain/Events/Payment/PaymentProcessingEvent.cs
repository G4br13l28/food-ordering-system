using FOS.Domain.Commons;
using FOS.Domain.PaymentAggregate.Enums;

namespace FOS.Domain.Events.Payment;

public class PaymentProcessingEvent : BaseEvent
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public PaymentMethod PaymentMethod { get; }
    public decimal Amount { get; }
    public string PaymentGateway { get; }
    public string TransactionId { get; }
    public string ProcessingReference { get; }

    public PaymentProcessingEvent(
        Guid paymentId,
        Guid orderId,
        PaymentMethod paymentMethod,
        decimal amount,
        string paymentGateway,
        string transactionId,
        string processingReference)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        PaymentMethod = paymentMethod;
        Amount = amount;
        PaymentGateway = paymentGateway;
        TransactionId = transactionId;
        ProcessingReference = processingReference;
    }
}