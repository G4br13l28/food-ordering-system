namespace FOS.Domain.OrderAggregate.ValueObjects;

public readonly record struct OrderId(Guid Value)
{
    public static OrderId NewOrderId() => new(Guid.NewGuid());
    public static OrderId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}