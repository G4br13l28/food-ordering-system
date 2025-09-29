using FOS.Domain.Commons;

namespace FOS.Domain.Events.Menu;

public class MenuItemUpdatedEvent : BaseEvent
{
    public Guid MenuItemId { get; }
    public Guid RestaurantId { get; }
    public string ItemName { get; }
    public decimal? PreviousPrice { get; }
    public decimal NewPrice { get; }
    public string? PreviousDescription { get; }
    public string NewDescription { get; }
    public string UpdatedBy { get; }
    public List<string> ChangedFields { get; }

    public MenuItemUpdatedEvent(
        Guid menuItemId,
        Guid restaurantId,
        string itemName,
        decimal? previousPrice,
        decimal newPrice,
        string? previousDescription,
        string newDescription,
        string updatedBy,
        List<string> changedFields)
    {
        MenuItemId = menuItemId;
        RestaurantId = restaurantId;
        ItemName = itemName;
        PreviousPrice = previousPrice;
        NewPrice = newPrice;
        PreviousDescription = previousDescription;
        NewDescription = newDescription;
        UpdatedBy = updatedBy;
        ChangedFields = changedFields ?? new List<string>();
    }

    public bool PriceChanged => PreviousPrice.HasValue && PreviousPrice != NewPrice;
    public bool DescriptionChanged => !string.Equals(PreviousDescription, NewDescription);
}