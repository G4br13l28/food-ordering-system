using FOS.Domain.Commons;
using FOS.Domain.RestaurantAggregate.Enums;

namespace FOS.Domain.Events.Restaurant;

public class RestaurantStatusChangedEvent : BaseEvent
{
    public Guid RestaurantId { get; }
    public string RestaurantName { get; }
    public RestaurantStatus PreviousStatus { get; }
    public RestaurantStatus NewStatus { get; }
    public string Reason { get; }
    public string ChangedBy { get; }

    public RestaurantStatusChangedEvent(
        Guid restaurantId,
        string restaurantName,
        RestaurantStatus previousStatus,
        RestaurantStatus newStatus,
        string reason,
        string changedBy)
    {
        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        Reason = reason;
        ChangedBy = changedBy;
    }
}