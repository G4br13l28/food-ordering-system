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

    public void UpdateBasicInfo(
        string? name = null,
        string? description = null,
        string? email = null,
        string? phoneNumber = null,
        string? cuisineType = null,
        TimeSpan? openingTime = null,
        TimeSpan? closingTime = null)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name;
        if (!string.IsNullOrWhiteSpace(description))
            Description = description;
        if (!string.IsNullOrWhiteSpace(email))
            Email = email;
        if (!string.IsNullOrWhiteSpace(phoneNumber))
            PhoneNumber = phoneNumber;
        if (!string.IsNullOrWhiteSpace(cuisineType))
            CuisineType = cuisineType;
        if (openingTime.HasValue)
            OpeningTime = openingTime.Value;
        if (closingTime.HasValue)
            ClosingTime = closingTime.Value;
    }

    public void UpdateAddress(
        string? street = null,
        string? city = null,
        string? state = null,
        string? zipCode = null,
        string? country = null)
    {
        if (!string.IsNullOrWhiteSpace(street))
            Street = street;
        if (!string.IsNullOrWhiteSpace(city))
            City = city;
        if (!string.IsNullOrWhiteSpace(state))
            State = state;
        if (!string.IsNullOrWhiteSpace(zipCode))
            ZipCode = zipCode;
        if (!string.IsNullOrWhiteSpace(country))
            Country = country;
    }

    public void ChangeStatus(RestaurantStatus status)
    {
        Status = status;
    }
}