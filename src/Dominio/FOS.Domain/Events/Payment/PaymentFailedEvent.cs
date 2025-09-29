using FOS.Domain.Commons;
using FOS.Domain.PaymentAggregate.Enums;

namespace FOS.Domain.Events.Payment;

public class PaymentFailedEvent : BaseEvent
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public PaymentMethod PaymentMethod { get; }
    public decimal Amount { get; }
    public string FailureReason { get; }
    public string? PaymentGateway { get; }
    public string? TransactionId { get; }
    public string CustomerInfo { get; }
    public bool IsRetryable { get; }

    public PaymentFailedEvent(
        Guid paymentId,
        Guid orderId,
        string orderNumber,
        PaymentMethod paymentMethod,
        decimal amount,
        string failureReason,
        string? paymentGateway,
        string? transactionId,
        string customerInfo,
        bool isRetryable)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        OrderNumber = orderNumber;
        PaymentMethod = paymentMethod;
        Amount = amount;
        FailureReason = failureReason;
        PaymentGateway = paymentGateway;
        TransactionId = transactionId;
        CustomerInfo = customerInfo;
        IsRetryable = isRetryable;
    }
}