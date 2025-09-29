using FOS.Domain.Commons;

namespace FOS.Domain.Events.Customer;

public class CustomerRegisteredEvent : BaseEvent
{
    public Guid CustomerId { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public string FullAddress { get; }

    public CustomerRegisteredEvent(
        Guid customerId,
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
        CustomerId = customerId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        FullAddress = $"{street}, {city}, {state} {zipCode}, {country}";
    }
}