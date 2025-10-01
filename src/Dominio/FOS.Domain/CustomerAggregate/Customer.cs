using FOS.Domain.Commons;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Domain.CustomerAggregate;

public class Customer : BaseAuditableEntity
{
    public CustomerId Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Street { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string ZipCode { get; private set; }
    public string Country { get; private set; }

    private Customer() { }

    public static Customer Create(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string street,
        string city,
        string state,
        string zipCode,
        string country)
    {
        return new Customer
        {
            Id = CustomerId.NewCustomerId(),
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber,
            Street = street,
            City = city,
            State = state,
            ZipCode = zipCode,
            Country = country
        };
    }

    public void UpdateBasicInfo(
        string firstName,
        string lastName,
        string email,
        string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public void UpdateAddress(
        string street,
        string city,
        string state,
        string zipCode,
        string country)
    {
        Street = street;
        City = city;
        State = state;
        ZipCode = zipCode;
        Country = country;
    }
}