namespace FOS.Domain.MenuAggregate.ValueObjects;

public readonly record struct MenuItemId(Guid Value)
{
    public static MenuItemId NewMenuItemId() => new(Guid.NewGuid());
    public static MenuItemId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}