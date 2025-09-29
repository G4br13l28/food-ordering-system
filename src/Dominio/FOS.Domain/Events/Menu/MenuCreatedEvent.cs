using FOS.Domain.Commons;

namespace FOS.Domain.Events.Menu;

public class MenuCreatedEvent : BaseEvent
{
    public Guid MenuId { get; }
    public Guid RestaurantId { get; }
    public string RestaurantName { get; }
    public string MenuName { get; }
    public string Description { get; }
    public int InitialItemCount { get; }
    public string CreatedBy { get; }

    public MenuCreatedEvent(
        Guid menuId,
        Guid restaurantId,
        string restaurantName,
        string menuName,
        string description,
        int initialItemCount,
        string createdBy)
    {
        MenuId = menuId;
        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        MenuName = menuName;
        Description = description;
        InitialItemCount = initialItemCount;
        CreatedBy = createdBy;
    }
}