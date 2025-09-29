using FOS.Domain.Commons;

namespace FOS.Domain.Events.Restaurant;

public class RestaurantUpdatedEvent : BaseEvent
{
    public Guid RestaurantId { get; }
    public string RestaurantName { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public TimeSpan OpeningTime { get; }
    public TimeSpan ClosingTime { get; }
    public string UpdatedBy { get; }
    public List<string> UpdatedFields { get; }

    public RestaurantUpdatedEvent(
        Guid restaurantId,
        string restaurantName,
        string email,
        string phoneNumber,
        TimeSpan openingTime,
        TimeSpan closingTime,
        string updatedBy,
        List<string> updatedFields)
    {
        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        Email = email;
        PhoneNumber = phoneNumber;
        OpeningTime = openingTime;
        ClosingTime = closingTime;
        UpdatedBy = updatedBy;
        UpdatedFields = updatedFields ?? new List<string>();
    }
}