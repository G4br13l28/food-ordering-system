namespace FOS.Domain.DeliveryDriverAggregate.ValueObjects;

public readonly record struct DeliveryDriverId(Guid Value)
{
    public static DeliveryDriverId NewDeliveryDriverId() => new(Guid.NewGuid());
    public static DeliveryDriverId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}