using FOS.Domain.Commons;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.Enums;

namespace FOS.Domain.DeliveryDriverAggregate;

public class DeliveryDriver : BaseAuditableEntity
{
    public DeliveryDriverId Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string LicenseNumber { get; private set; }
    public string VehicleType { get; private set; }
    public string VehiclePlate { get; private set; }
    public DriverStatus Status { get; private set; }

    private DeliveryDriver() { }

    public static DeliveryDriver Create(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string licenseNumber,
        string vehicleType,
        string vehiclePlate)
    {
        return new DeliveryDriver
        {
            Id = DeliveryDriverId.NewDeliveryDriverId(),
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber,
            LicenseNumber = licenseNumber,
            VehicleType = vehicleType,
            VehiclePlate = vehiclePlate,
            Status = DriverStatus.Available
        };
    }

    public void UpdateBasicInfo(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string licenseNumber,
        string vehicleType,
        string vehiclePlate)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        LicenseNumber = licenseNumber;
        VehicleType = vehicleType;
        VehiclePlate = vehiclePlate;
    }

    public void UpdateStatus(DriverStatus status)
    {
        Status = status;
    }
}