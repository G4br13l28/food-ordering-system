using FOS.Domain.Commons;
using FOS.Domain.PaymentAggregate.Enums;

namespace FOS.Domain.Events.Payment;

public class PaymentRefundedEvent : BaseEvent
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public PaymentMethod OriginalPaymentMethod { get; }
    public decimal RefundAmount { get; }
    public decimal OriginalAmount { get; }
    public string RefundReason { get; }
    public string? RefundTransactionId { get; }
    public string? OriginalTransactionId { get; }
    public string ProcessedBy { get; }
    public string CustomerInfo { get; }

    public PaymentRefundedEvent(
        Guid paymentId,
        Guid orderId,
        string orderNumber,
        PaymentMethod originalPaymentMethod,
        decimal refundAmount,
        decimal originalAmount,
        string refundReason,
        string? refundTransactionId,
        string? originalTransactionId,
        string processedBy,
        string customerInfo)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        OrderNumber = orderNumber;
        OriginalPaymentMethod = originalPaymentMethod;
        RefundAmount = refundAmount;
        OriginalAmount = originalAmount;
        RefundReason = refundReason;
        RefundTransactionId = refundTransactionId;
        OriginalTransactionId = originalTransactionId;
        ProcessedBy = processedBy;
        CustomerInfo = customerInfo;
    }

    public bool IsFullRefund => RefundAmount == OriginalAmount;
    public bool IsPartialRefund => RefundAmount < OriginalAmount;
}