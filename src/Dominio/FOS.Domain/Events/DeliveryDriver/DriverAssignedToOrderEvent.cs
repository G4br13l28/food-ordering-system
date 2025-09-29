using FOS.Domain.Commons;

namespace FOS.Domain.Events.DeliveryDriver;

public class DriverAssignedToOrderEvent : BaseEvent
{
    public Guid DriverId { get; }
    public string DriverName { get; }
    public string DriverPhone { get; }
    public string VehicleInfo { get; }
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public string DeliveryAddress { get; }
    public DateTime? EstimatedDeliveryTime { get; }
    public string CustomerInfo { get; }
    public string AssignedBy { get; }

    public DriverAssignedToOrderEvent(
        Guid driverId,
        string driverName,
        string driverPhone,
        string vehicleType,
        string vehiclePlate,
        Guid orderId,
        string orderNumber,
        string deliveryAddress,
        DateTime? estimatedDeliveryTime,
        string customerInfo,
        string assignedBy)
    {
        DriverId = driverId;
        DriverName = driverName;
        DriverPhone = driverPhone;
        VehicleInfo = $"{vehicleType} - {vehiclePlate}";
        OrderId = orderId;
        OrderNumber = orderNumber;
        DeliveryAddress = deliveryAddress;
        EstimatedDeliveryTime = estimatedDeliveryTime;
        CustomerInfo = customerInfo;
        AssignedBy = assignedBy;
    }
}