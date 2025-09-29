using FOS.Domain.Commons;

namespace FOS.Domain.Events.Restaurant;

public class RestaurantRegisteredEvent : BaseEvent
{
    public Guid RestaurantId { get; }
    public string Name { get; }
    public string Description { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public string CuisineType { get; }
    public string FullAddress { get; }
    public TimeSpan OpeningTime { get; }
    public TimeSpan ClosingTime { get; }

    public RestaurantRegisteredEvent(
        Guid restaurantId,
        string name,
        string description,
        string email,
        string phoneNumber,
        string cuisineType,
        string street,
        string city,
        string state,
        string zipCode,
        string country,
        TimeSpan openingTime,
        TimeSpan closingTime)
    {
        RestaurantId = restaurantId;
        Name = name;
        Description = description;
        Email = email;
        PhoneNumber = phoneNumber;
        CuisineType = cuisineType;
        FullAddress = $"{street}, {city}, {state} {zipCode}, {country}";
        OpeningTime = openingTime;
        ClosingTime = closingTime;
    }
}