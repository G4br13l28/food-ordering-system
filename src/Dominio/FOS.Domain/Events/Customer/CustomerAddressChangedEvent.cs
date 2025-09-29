using FOS.Domain.Commons;

namespace FOS.Domain.Events.Customer;

public class CustomerAddressChangedEvent : BaseEvent
{
    public Guid CustomerId { get; }
    public string PreviousAddress { get; }
    public string NewAddress { get; }
    public string Reason { get; }

    public CustomerAddressChangedEvent(
        Guid customerId,
        string previousAddress,
        string newAddress,
        string reason = "Customer update")
    {
        CustomerId = customerId;
        PreviousAddress = previousAddress;
        NewAddress = newAddress;
        Reason = reason;
    }
}