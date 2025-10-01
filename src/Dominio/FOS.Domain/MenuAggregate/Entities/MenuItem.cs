using FOS.Domain.Commons;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Domain.MenuAggregate.Entities;

public class MenuItem : BaseEntity
{
    public MenuItemId Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public string Category { get; private set; }
    public bool IsAvailable { get; private set; }
    public string? ImageUrl { get; private set; }

    private MenuItem() { }

    public static MenuItem Create(
        string name,
        string description,
        decimal price,
        string category,
        bool isAvailable = true,
        string? imageUrl = null)
    {
        return new MenuItem
        {
            Id = MenuItemId.NewMenuItemId(),
            Name = name,
            Description = description,
            Price = price,
            Category = category,
            IsAvailable = isAvailable,
            ImageUrl = imageUrl
        };
    }

    public void UpdateDetails(
        string name,
        string description,
        decimal? price,
        string category,
        bool? isAvailable,
        string? imageUrl)
    {
        Name = name;
        Description = description;
        Price = price ?? 0m;
        Category = category;
        IsAvailable = isAvailable ?? false;
        ImageUrl = imageUrl;
    }
}