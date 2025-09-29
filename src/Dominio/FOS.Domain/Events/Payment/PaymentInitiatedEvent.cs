using FOS.Domain.Commons;
using FOS.Domain.PaymentAggregate.Enums;

namespace FOS.Domain.Events.Payment;

public class PaymentInitiatedEvent : BaseEvent
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public PaymentMethod PaymentMethod { get; }
    public decimal Amount { get; }
    public string? PaymentGateway { get; }
    public string? TransactionId { get; }
    public string CustomerInfo { get; }

    public PaymentInitiatedEvent(
        Guid paymentId,
        Guid orderId,
        string orderNumber,
        PaymentMethod paymentMethod,
        decimal amount,
        string? paymentGateway,
        string? transactionId,
        string customerInfo)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        OrderNumber = orderNumber;
        PaymentMethod = paymentMethod;
        Amount = amount;
        PaymentGateway = paymentGateway;
        TransactionId = transactionId;
        CustomerInfo = customerInfo;
    }
}