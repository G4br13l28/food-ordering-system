using FOS.Domain.Commons;

namespace FOS.Domain.Events.Menu;

public class MenuItemAvailabilityChangedEvent : BaseEvent
{
    public Guid MenuItemId { get; }
    public Guid RestaurantId { get; }
    public string ItemName { get; }
    public bool PreviousAvailability { get; }
    public bool NewAvailability { get; }
    public string Reason { get; }
    public string ChangedBy { get; }

    public MenuItemAvailabilityChangedEvent(
        Guid menuItemId,
        Guid restaurantId,
        string itemName,
        bool previousAvailability,
        bool newAvailability,
        string reason,
        string changedBy)
    {
        MenuItemId = menuItemId;
        RestaurantId = restaurantId;
        ItemName = itemName;
        PreviousAvailability = previousAvailability;
        NewAvailability = newAvailability;
        Reason = reason;
        ChangedBy = changedBy;
    }

    public string AvailabilityStatus => NewAvailability ? "Available" : "Unavailable";
    public bool IsNowAvailable => NewAvailability;
    public bool IsNowUnavailable => !NewAvailability;
}