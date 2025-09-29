using AutoMapper;

// Customer Commands
using FOS.Application.UseCases.Features.Customers.Commands;
using CustomerAddress = FOS.Application.UseCases.Features.Customers.Commands.Address;

// Restaurant Commands
using FOS.Application.UseCases.Features.Restaurants.Commands;
using RestaurantCommandAddress = FOS.Application.UseCases.Features.Restaurants.Commands.RestaurantAddress;

// Menu Commands
using FOS.Application.UseCases.Features.Menus.Commands;

// Order Commands
using FOS.Application.UseCases.Features.Orders.Commands;

// Payment Commands
using FOS.Application.UseCases.Features.Payments.Commands;

// DeliveryDriver Commands
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

// Domain Aggregates
using FOS.Domain.CustomerAggregate;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.MenuAggregate;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Domain.OrderAggregate;
using FOS.Domain.OrderAggregate.Entities;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.DeliveryDriverAggregate;

namespace FOS.Application.UseCases.Commons.Mappings;

public class MappingsProfile : Profile
{
    public MappingsProfile()
    {
        ConfigureCustomerMappings();
        ConfigureRestaurantMappings();
        ConfigureMenuMappings();
        ConfigureOrderMappings();
        ConfigurePaymentMappings();
        ConfigureDeliveryDriverMappings();
    }

    #region Customer Mappings
    private void ConfigureCustomerMappings()
    {
        // CreateCustomerCommand → Customer
        CreateMap<CreateCustomerCommand, Customer>()
            .ConstructUsing(src => Customer.Create(
                src.FirstName,
                src.LastName,
                src.Email,
                src.PhoneNumber,
                src.Address.Street,
                src.Address.City,
                src.Address.State,
                src.Address.ZipCode,
                src.Address.Country))
            .ForAllMembers(opt => opt.Ignore()); // Ignore all members since we use ConstructUsing

        // UpdateCustomerCommand → Customer (for partial updates)
        CreateMap<UpdateCustomerCommand, Customer>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                    .ForAllMembers(opt => opt.Ignore());

        // Customer → Response DTOs (reverse mappings if needed)
        CreateMap<Customer, CreateCustomerCommand>()
            .ConstructUsing(src => new CreateCustomerCommand(
                src.FirstName,
                src.LastName,
                src.Email,
                src.PhoneNumber,
                new CustomerAddress(
                    src.Street,
                    src.City,
                    src.State,
                    src.ZipCode,
                    src.Country)));
    }
    #endregion

    #region Restaurant Mappings
    private void ConfigureRestaurantMappings()
    {
        // CreateRestaurantCommand → Restaurant
        CreateMap<CreateRestaurantCommand, Restaurant>()
            .ConstructUsing(src => Restaurant.Create(
                src.Name,
                src.Description,
                src.Email,
                src.PhoneNumber,
                src.Address.Street,
                src.Address.City,
                src.Address.State,
                src.Address.ZipCode,
                src.Address.Country,
                src.CuisineType,
                src.OpeningTime,
                src.ClosingTime))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateRestaurantCommand → Restaurant (for partial updates)
        CreateMap<UpdateRestaurantCommand, Restaurant>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.RestaurantId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
            .ForAllMembers(opt => opt.Ignore());

        // Restaurant → Response DTOs (reverse mappings if needed)
        CreateMap<Restaurant, CreateRestaurantCommand>()
            .ConstructUsing(src => new CreateRestaurantCommand(
                src.Name,
                src.Description,
                src.Email,
                src.PhoneNumber,
                new RestaurantCommandAddress(
                    src.Street,
                    src.City,
                    src.State,
                    src.ZipCode,
                    src.Country),
                src.CuisineType,
                src.OpeningTime,
                src.ClosingTime));
    }
    #endregion

    #region Menu Mappings
    private void ConfigureMenuMappings()
    {
        // CreateMenuCommand → Menu
        CreateMap<CreateMenuCommand, Menu>()
            .ConstructUsing(src => Menu.Create(
                src.RestaurantId,
                src.Name,
                src.Description))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateMenuCommand → Menu (for partial updates)
        CreateMap<UpdateMenuCommand, Menu>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MenuId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForAllMembers(opt => opt.Ignore());

        // AddMenuItemCommand → MenuItem
        CreateMap<AddMenuItemCommand, MenuItem>()
            .ConstructUsing(src => MenuItem.Create(
                src.Name,
                src.Description,
                src.Price,
                src.Category,
                src.IsAvailable,
                src.ImageUrl))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateMenuItemCommand → MenuItem (for partial updates)
        CreateMap<UpdateMenuItemCommand, MenuItem>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MenuItemId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
            .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.IsAvailable))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
            .ForAllMembers(opt => opt.Ignore());

        // Menu/MenuItem → Response DTOs (reverse mappings)
        CreateMap<Menu, CreateMenuCommand>()
            .ConstructUsing(src => new CreateMenuCommand(
                src.RestaurantId,
                src.Name,
                src.Description));

        CreateMap<MenuItem, AddMenuItemCommand>()
            .ConstructUsing(src => new AddMenuItemCommand(
                default, // MenuId will be set by handler
                src.Name,
                src.Description,
                src.Price,
                src.Category,
                src.IsAvailable,
                src.ImageUrl));
    }
    #endregion

    #region Order Mappings
    private void ConfigureOrderMappings()
    {
        // CreateOrderCommand → Order
        CreateMap<CreateOrderCommand, Order>()
            .ConstructUsing(src => Order.Create(
                "Customer Name", // This should come from Customer lookup
                Domain.Enums.OrderType.Delivery, // This should be determined from command
                null, // CustomerPhone
                null, // CustomerEmail
                src.CustomerId,
                src.RestaurantId))
            .ForAllMembers(opt => opt.Ignore());

        // OrderItemRequest → OrderItem (helper mapping)
        CreateMap<OrderItemRequest, OrderItem>()
            .ConstructUsing(src => OrderItem.Create(
                src.MenuItemId,
                "Item Name", // This should come from MenuItem lookup
                src.Price,
                src.Quantity,
                src.SpecialInstructions))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateOrderStatusCommand → Order (for status updates)
        CreateMap<UpdateOrderStatusCommand, Order>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OrderId))
            .ForAllMembers(opt => opt.Ignore());

        // CancelOrderCommand → Order (for cancellation)
        CreateMap<CancelOrderCommand, Order>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OrderId))
            .ForAllMembers(opt => opt.Ignore());

        // AssignDeliveryDriverCommand → Order (for driver assignment)
        CreateMap<AssignDeliveryDriverCommand, Order>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OrderId))
            .ForAllMembers(opt => opt.Ignore());

        // Order → Response DTOs (reverse mappings)
        CreateMap<Order, CreateOrderCommand>()
            .ConstructUsing(src => new CreateOrderCommand(
                src.CustomerId ?? default,
                src.RestaurantId ?? default,
                src.OrderItems.Select(oi => new OrderItemRequest(
                    oi.MenuItemId,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.SpecialInstructions)).ToList(),
                src.DeliveryAddress ?? ""));

        CreateMap<OrderItem, OrderItemRequest>()
            .ConstructUsing(src => new OrderItemRequest(
                src.MenuItemId,
                src.Quantity,
                src.UnitPrice,
                src.SpecialInstructions));
    }
    #endregion

    #region Payment Mappings
    private void ConfigurePaymentMappings()
    {
        // CreatePaymentCommand → Payment
        CreateMap<CreatePaymentCommand, Payment>()
            .ConstructUsing(src => Payment.Create(
                src.OrderId,
                src.PaymentMethod,
                src.Amount))
            .ForAllMembers(opt => opt.Ignore());

        // ProcessPaymentCommand → Payment (for processing)
        CreateMap<ProcessPaymentCommand, Payment>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PaymentId))
            .ForAllMembers(opt => opt.Ignore());

        // CompletePaymentCommand → Payment (for completion)
        CreateMap<CompletePaymentCommand, Payment>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PaymentId))
            .ForAllMembers(opt => opt.Ignore());

        // FailPaymentCommand → Payment (for failure)
        CreateMap<FailPaymentCommand, Payment>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PaymentId))
            .ForAllMembers(opt => opt.Ignore());

        // RefundPaymentCommand → Payment (for refund)
        CreateMap<RefundPaymentCommand, Payment>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PaymentId))
            .ForAllMembers(opt => opt.Ignore());

        // CancelPaymentCommand → Payment (for cancellation)
        CreateMap<CancelPaymentCommand, Payment>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PaymentId))
            .ForAllMembers(opt => opt.Ignore());

        // Payment → Response DTOs (reverse mappings)
        CreateMap<Payment, CreatePaymentCommand>()
            .ConstructUsing(src => new CreatePaymentCommand(
                src.OrderId,
                src.PaymentMethod,
                src.Amount));
    }
    #endregion

    #region DeliveryDriver Mappings
    private void ConfigureDeliveryDriverMappings()
    {
        // CreateDeliveryDriverCommand → DeliveryDriver
        CreateMap<CreateDeliveryDriverCommand, DeliveryDriver>()
            .ConstructUsing(src => DeliveryDriver.Create(
                src.FirstName,
                src.LastName,
                src.Email,
                src.PhoneNumber,
                src.LicenseNumber,
                src.VehicleType,
                src.VehiclePlate))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateDeliveryDriverCommand → DeliveryDriver (for partial updates)
        CreateMap<UpdateDeliveryDriverCommand, DeliveryDriver>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DeliveryDriverId))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateDriverAvailabilityCommand → DeliveryDriver (for status updates)
        CreateMap<UpdateDriverAvailabilityCommand, DeliveryDriver>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DeliveryDriverId))
            .ForAllMembers(opt => opt.Ignore());

        // DeliveryDriver → Response DTOs (reverse mappings)
        CreateMap<DeliveryDriver, CreateDeliveryDriverCommand>()
            .ConstructUsing(src => new CreateDeliveryDriverCommand(
                src.FirstName,
                src.LastName,
                src.Email,
                src.PhoneNumber,
                src.LicenseNumber,
                src.VehicleType,
                src.VehiclePlate));
    }
    #endregion
}