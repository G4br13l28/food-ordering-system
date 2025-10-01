using MediatR;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.OrderAggregate;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Entities;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Commands;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderId>
{
    private readonly IFoodOrderingDbContext _context;
    private readonly IMapper _mapper;

    public CreateOrderHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<OrderId> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Get customer and restaurant info for order creation
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken);

        if (customer == null)
            throw new NotFoundException($"Customer with ID {request.CustomerId.Value} not found");

        if (restaurant == null)
            throw new NotFoundException($"Restaurant with ID {request.RestaurantId.Value} not found");

        // Create order with customer and restaurant information
        var order = Order.Create(
            customer.FirstName + " " + customer.LastName,
            Domain.Enums.OrderType.Delivery,
            customer.PhoneNumber,
            customer.Email,
            request.CustomerId,
            request.RestaurantId);

        // Add order items
        foreach (var itemRequest in request.Items)
        {
            // Get menu item details
            var menuItem = await _context.Menus
                .SelectMany(m => m.MenuItems)
                .FirstOrDefaultAsync(mi => mi.Id == itemRequest.MenuItemId, cancellationToken);

            if (menuItem == null)
                throw new NotFoundException($"MenuItem with ID {itemRequest.MenuItemId.Value} not found");

            var orderItem = OrderItem.Create(
                itemRequest.MenuItemId,
                menuItem.Name,
                itemRequest.Price,
                itemRequest.Quantity,
                itemRequest.SpecialInstructions);

            order.AddOrderItem(orderItem.MenuItemId, orderItem.ItemName, orderItem.UnitPrice, orderItem.Quantity, orderItem.SpecialInstructions);
        }

        // Set delivery address
        order.SetDeliveryAddress(request.DeliveryAddress);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}