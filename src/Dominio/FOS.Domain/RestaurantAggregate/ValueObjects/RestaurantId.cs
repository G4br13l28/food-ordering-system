namespace FOS.Domain.RestaurantAggregate.ValueObjects;

public readonly record struct RestaurantId(Guid Value)
{
    public static RestaurantId NewRestaurantId() => new(Guid.NewGuid());
    public static RestaurantId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}