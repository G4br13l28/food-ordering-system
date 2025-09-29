namespace FOS.Domain.PaymentAggregate.ValueObjects;

public readonly record struct PaymentId(Guid Value)
{
    public static PaymentId NewPaymentId() => new(Guid.NewGuid());
    public static PaymentId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}