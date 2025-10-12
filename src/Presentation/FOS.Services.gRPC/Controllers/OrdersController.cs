using Microsoft.AspNetCore.Mvc;
using MediatR;
using FOS.Application.UseCases.Features.Orders.Commands;
using FOS.Application.UseCases.Features.Orders.Queries;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Enums;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;

namespace FOS.Services.gRPC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Crea el encabezado de una nueva orden sin items
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        _logger.LogInformation("Creating order header for customer: {CustomerId}", request.CustomerId);

        var command = new CreateOrderCommand(
            CustomerId.Create(Guid.Parse(request.CustomerId)),
            RestaurantId.Create(Guid.Parse(request.RestaurantId)),
            new List<OrderItemRequest>(), // Lista vacía - items se agregan después
            string.Empty // Sin dirección de entrega inicialmente
        );

        var orderId = await _mediator.Send(command);

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        return CreatedAtAction(nameof(GetOrder), new { id = orderId.Value }, order);
    }

    /// <summary>
    /// Obtiene una orden por su ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        _logger.LogInformation("Getting order: {Id}", id);

        var orderId = OrderId.Create(id);
        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        if (order == null)
            return NotFound($"Order with id {id} not found");

        return Ok(order);
    }

    /// <summary>
    /// Agrega un item a una orden existente
    /// </summary>
    [HttpPost("{orderId}/items")]
    public async Task<IActionResult> AddOrderItem(Guid orderId, [FromBody] AddOrderItemRequest request)
    {
        _logger.LogInformation("Adding item to order: {OrderId}", orderId);

        var command = new AddOrderItemCommand(
            OrderId.Create(orderId),
            MenuItemId.Create(Guid.Parse(request.MenuItemId)),
            request.ItemName,
            request.UnitPrice,
            request.Quantity,
            request.SpecialInstructions);

        var success = await _mediator.Send(command);

        if (!success)
            return NotFound($"Order with id {orderId} not found");

        var query = new GetOrderByIdQuery(OrderId.Create(orderId));
        var order = await _mediator.Send(query);

        return Ok(order);
    }

    /// <summary>
    /// Remueve un item de una orden existente
    /// </summary>
    [HttpDelete("{orderId}/items/{menuItemId}")]
    public async Task<IActionResult> RemoveOrderItem(Guid orderId, Guid menuItemId)
    {
        _logger.LogInformation("Removing item from order: {OrderId}", orderId);

        var command = new RemoveOrderItemCommand(
            OrderId.Create(orderId),
            MenuItemId.Create(menuItemId));

        var success = await _mediator.Send(command);

        if (!success)
            return NotFound($"Order with id {orderId} not found");

        var query = new GetOrderByIdQuery(OrderId.Create(orderId));
        var order = await _mediator.Send(query);

        return Ok(order);
    }

    /// <summary>
    /// Actualiza el estado de una orden
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusRequest request)
    {
        _logger.LogInformation("Updating order status: {OrderId} to {Status}", id, request.Status);

        var orderId = OrderId.Create(id);
        var command = new UpdateOrderStatusCommand(orderId, request.Status);
        var success = await _mediator.Send(command);

        if (!success)
            return NotFound($"Order with id {id} not found");

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        return Ok(order);
    }

    /// <summary>
    /// Confirma una orden (cambia estado a Confirmed)
    /// </summary>
    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> ConfirmOrder(Guid id)
    {
        _logger.LogInformation("Confirming order: {OrderId}", id);

        var orderId = OrderId.Create(id);
        var command = new UpdateOrderStatusCommand(orderId, OrderStatus.Confirmed);
        var success = await _mediator.Send(command);

        if (!success)
            return NotFound($"Order with id {id} not found");

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        return Ok(order);
    }

    /// <summary>
    /// Cancela una orden
    /// </summary>
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id, [FromBody] CancelOrderRequest request)
    {
        _logger.LogInformation("Cancelling order: {OrderId}", id);

        var orderId = OrderId.Create(id);
        var command = new CancelOrderCommand(orderId, request.Reason);
        var success = await _mediator.Send(command);

        if (!success)
            return NotFound($"Order with id {id} not found");

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        return Ok(order);
    }

    /// <summary>
    /// Asigna un conductor de delivery a una orden
    /// </summary>
    [HttpPost("{id}/assign-driver")]
    public async Task<IActionResult> AssignDeliveryDriver(Guid id, [FromBody] AssignDeliveryDriverRequest request)
    {
        _logger.LogInformation("Assigning driver: {DriverId} to order: {OrderId}", request.DeliveryDriverId, id);

        var orderId = OrderId.Create(id);
        var driverId = DeliveryDriverId.Create(Guid.Parse(request.DeliveryDriverId));

        var command = new AssignDeliveryDriverCommand(orderId, driverId);
        var success = await _mediator.Send(command);

        if (!success)
            return NotFound("Order or driver not found");

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        return Ok(order);
    }

    /// <summary>
    /// Marca una orden como entregada
    /// </summary>
    [HttpPost("{id}/mark-delivered")]
    public async Task<IActionResult> MarkAsDelivered(Guid id)
    {
        _logger.LogInformation("Marking order as delivered: {OrderId}", id);

        var orderId = OrderId.Create(id);
        var command = new UpdateOrderStatusCommand(orderId, OrderStatus.Delivered);
        var success = await _mediator.Send(command);

        if (!success)
            return NotFound($"Order with id {id} not found");

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        return Ok(order);
    }
}

// DTOs para las requests
public record CreateOrderRequest(string CustomerId, string RestaurantId);
public record AddOrderItemRequest(string MenuItemId, string ItemName, decimal UnitPrice, int Quantity, string? SpecialInstructions);
public record UpdateOrderStatusRequest(OrderStatus Status);
public record CancelOrderRequest(string Reason);
public record AssignDeliveryDriverRequest(string DeliveryDriverId);
