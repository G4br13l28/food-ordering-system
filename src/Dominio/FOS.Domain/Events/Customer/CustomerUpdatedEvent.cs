using FOS.Domain.Commons;

namespace FOS.Domain.Events.Customer;

public class CustomerUpdatedEvent : BaseEvent
{
    public Guid CustomerId { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public string UpdatedBy { get; }

    public CustomerUpdatedEvent(
        Guid customerId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string updatedBy)
    {
        CustomerId = customerId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        UpdatedBy = updatedBy;
    }
}