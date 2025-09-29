using FOS.Domain.Commons;
using FOS.Domain.PaymentAggregate.ValueObjects;
using FOS.Domain.PaymentAggregate.Enums;
using FOS.Domain.OrderAggregate.ValueObjects;

namespace FOS.Domain.PaymentAggregate;

public class Payment : BaseAuditableEntity
{
    public PaymentId Id { get; private set; }
    public OrderId OrderId { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? TransactionId { get; private set; }
    public string? PaymentGateway { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public string? FailureReason { get; private set; }

    private Payment() { }

    public static Payment Create(
        OrderId orderId,
        PaymentMethod paymentMethod,
        decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        return new Payment
        {
            Id = PaymentId.NewPaymentId(),
            OrderId = orderId,
            PaymentMethod = paymentMethod,
            Amount = amount,
            Status = PaymentStatus.Pending
        };
    }

    public void MarkAsProcessing(string? transactionId = null, string? paymentGateway = null)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Cannot mark payment as processing when status is {Status}");

        Status = PaymentStatus.Processing;
        TransactionId = transactionId;
        PaymentGateway = paymentGateway;
    }

    public void MarkAsCompleted(string transactionId)
    {
        if (Status != PaymentStatus.Processing)
            throw new InvalidOperationException($"Cannot mark payment as completed when status is {Status}");

        if (string.IsNullOrWhiteSpace(transactionId))
            throw new ArgumentException("Transaction ID is required when completing payment", nameof(transactionId));

        Status = PaymentStatus.Completed;
        TransactionId = transactionId;
        ProcessedAt = DateTime.UtcNow;
        FailureReason = null;
    }

    public void MarkAsFailed(string failureReason)
    {
        if (Status == PaymentStatus.Completed || Status == PaymentStatus.Refunded)
            throw new InvalidOperationException($"Cannot mark payment as failed when status is {Status}");

        if (string.IsNullOrWhiteSpace(failureReason))
            throw new ArgumentException("Failure reason is required", nameof(failureReason));

        Status = PaymentStatus.Failed;
        FailureReason = failureReason;
    }

    public void MarkAsRefunded()
    {
        if (Status != PaymentStatus.Completed)
            throw new InvalidOperationException("Can only refund completed payments");

        Status = PaymentStatus.Refunded;
    }

    public void Cancel()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Cannot cancel payment when status is {Status}");

        Status = PaymentStatus.Cancelled;
    }

    public bool IsCompleted => Status == PaymentStatus.Completed;
    public bool IsFailed => Status == PaymentStatus.Failed;
    public bool IsPending => Status == PaymentStatus.Pending;
    public bool IsRefunded => Status == PaymentStatus.Refunded;
    public bool IsCancelled => Status == PaymentStatus.Cancelled;
}