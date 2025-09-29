namespace FOS.Domain.MenuAggregate.ValueObjects;

public readonly record struct MenuId(Guid Value)
{
    public static MenuId NewMenuId() => new(Guid.NewGuid());
    public static MenuId Create(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}