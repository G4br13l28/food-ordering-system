using FOS.Domain.Commons;

namespace FOS.Domain.Events.Menu;

public class MenuItemAddedEvent : BaseEvent
{
    public Guid MenuId { get; }
    public Guid MenuItemId { get; }
    public Guid RestaurantId { get; }
    public string ItemName { get; }
    public string Description { get; }
    public decimal Price { get; }
    public string Category { get; }
    public bool IsAvailable { get; }
    public string? ImageUrl { get; }
    public string AddedBy { get; }

    public MenuItemAddedEvent(
        Guid menuId,
        Guid menuItemId,
        Guid restaurantId,
        string itemName,
        string description,
        decimal price,
        string category,
        bool isAvailable,
        string? imageUrl,
        string addedBy)
    {
        MenuId = menuId;
        MenuItemId = menuItemId;
        RestaurantId = restaurantId;
        ItemName = itemName;
        Description = description;
        Price = price;
        Category = category;
        IsAvailable = isAvailable;
        ImageUrl = imageUrl;
        AddedBy = addedBy;
    }
}