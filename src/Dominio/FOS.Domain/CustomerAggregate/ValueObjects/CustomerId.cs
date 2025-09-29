namespace FOS.Domain.CustomerAggregate.ValueObjects;

public readonly record struct CustomerId(Guid Value)
{
    public static CustomerId NewCustomerId() => new(Guid.NewGuid());
    public static CustomerId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}