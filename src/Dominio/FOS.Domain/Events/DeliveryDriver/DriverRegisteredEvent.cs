using FOS.Domain.Commons;
using FOS.Domain.DeliveryDriverAggregate.Enums;

namespace FOS.Domain.Events.DeliveryDriver;

public class DriverRegisteredEvent : BaseEvent
{
    public Guid DriverId { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public string LicenseNumber { get; }
    public string VehicleType { get; }
    public string VehiclePlate { get; }
    public DriverStatus InitialStatus { get; }
    public string RegisteredBy { get; }

    public DriverRegisteredEvent(
        Guid driverId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string licenseNumber,
        string vehicleType,
        string vehiclePlate,
        DriverStatus initialStatus,
        string registeredBy)
    {
        DriverId = driverId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        LicenseNumber = licenseNumber;
        VehicleType = vehicleType;
        VehiclePlate = vehiclePlate;
        InitialStatus = initialStatus;
        RegisteredBy = registeredBy;
    }

    public string FullName => $"{FirstName} {LastName}";
}