using FOS.Domain.Commons;

namespace FOS.Domain.Entities;

public class Payment : BaseAuditableEntity
{
    public Guid OrderId { get; private set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Status { get; private set; } = "Pending";
    public string? TransactionId { get; set; }
    public string? PaymentGateway { get; set; }
    public DateTime? ProcessedAt { get; private set; }
    public string? FailureReason { get; set; }

    public Payment() { }

    public Payment(Guid orderId, string paymentMethod, decimal amount)
    {
        OrderId = orderId;
        PaymentMethod = paymentMethod;
        Amount = amount;
    }

    public void MarkAsProcessing(string? transactionId = null, string? paymentGateway = null)
    {
        Status = "Processing";
        TransactionId = transactionId;
        PaymentGateway = paymentGateway;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted(string transactionId)
    {
        Status = "Completed";
        TransactionId = transactionId;
        ProcessedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        FailureReason = null;
    }

    public void MarkAsFailed(string failureReason)
    {
        Status = "Failed";
        FailureReason = failureReason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsRefunded()
    {
        Status = "Refunded";
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsCompleted => Status == "Completed";
    public bool IsFailed => Status == "Failed";
    public bool IsPending => Status == "Pending";
}