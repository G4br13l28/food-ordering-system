using FOS.Domain.Commons;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.Enums;

namespace FOS.Domain.RestaurantAggregate;

public class Restaurant : BaseAuditableEntity
{
    public RestaurantId Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Street { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string ZipCode { get; private set; }
    public string Country { get; private set; }
    public string CuisineType { get; private set; }
    public TimeSpan OpeningTime { get; private set; }
    public TimeSpan ClosingTime { get; private set; }
    public RestaurantStatus Status { get; private set; }

    private Restaurant() { }

    public static Restaurant Create(
        string name,
        string description,
        string email,
        string phoneNumber,
        string street,
        string city,
        string state,
        string zipCode,
        string country,
        string cuisineType,
        TimeSpan openingTime,
        TimeSpan closingTime)
    {
        return new Restaurant
        {
            Id = RestaurantId.NewRestaurantId(),
            Name = name,
            Description = description,
            Email = email,
            PhoneNumber = phoneNumber,
            Street = street,
            City = city,
            State = state,
            ZipCode = zipCode,
            Country = country,
            CuisineType = cuisineType,
            OpeningTime = openingTime,
            ClosingTime = closingTime,
            Status = RestaurantStatus.Active
        };
    }
}