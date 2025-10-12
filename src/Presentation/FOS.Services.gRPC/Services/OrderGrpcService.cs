using AutoMapper;
using FOS.Application.UseCases.Features.Orders.Commands;
using FOS.Application.UseCases.Features.Orders.Queries;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Enums;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Services.gRPC.Protos;
using Grpc.Core;
using MediatR;

namespace FOS.Services.gRPC.Services;

public class OrderGrpcService : OrderService.OrderServiceBase
{
    private readonly ILogger<OrderGrpcService> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public OrderGrpcService(ILogger<OrderGrpcService> logger,
        IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    public override async Task<CreateOrderResponse> CreateOrder(
        CreateOrderRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Creating order header for customer: {CustomerId}", request.CustomerId);

        // Crear orden con lista vacía de items
        // Los items se agregarán después usando AddOrderItem
        var command = new CreateOrderCommand(
            CustomerId.Create(Guid.Parse(request.CustomerId)),
            RestaurantId.Create(Guid.Parse(request.RestaurantId)),
            new List<OrderItemRequest>(), // Lista vacía - items se agregan después
            string.Empty // Sin dirección de entrega inicialmente
        );

        var orderId = await _mediator.Send(command);

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        if (order == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Order creation failed"));
        }

        var orderProto = _mapper.Map<Order>(order);

        return new CreateOrderResponse
        {
            Order = orderProto
        };
    }

    public override async Task<GetOrderResponse> GetOrder(
        GetOrderRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting order: {Id}", request.Id);

        var orderId = OrderId.Create(Guid.Parse(request.Id));
        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        if (order == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order with id {request.Id} not found"));
        }

        var orderProto = _mapper.Map<Order>(order);

        return new GetOrderResponse
        {
            Order = orderProto
        };
    }

    public override async Task<AddOrderItemResponse> AddOrderItem(
        AddOrderItemRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Adding item to order: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var menuItemId = MenuItemId.Create(Guid.Parse(request.MenuItemId));

        var command = new AddOrderItemCommand(
            orderId,
            menuItemId,
            request.ItemName,
            (decimal)request.UnitPrice,
            request.Quantity,
            request.SpecialInstructions);

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order with id {request.OrderId} not found"));
        }

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        var orderProto = _mapper.Map<Order>(order);

        return new AddOrderItemResponse
        {
            Order = orderProto
        };
    }

    public override async Task<RemoveOrderItemResponse> RemoveOrderItem(
        RemoveOrderItemRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Removing item from order: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var menuItemId = MenuItemId.Create(Guid.Parse(request.MenuItemId));

        var command = new RemoveOrderItemCommand(orderId, menuItemId);
        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order with id {request.OrderId} not found"));
        }

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        var orderProto = _mapper.Map<Order>(order);

        return new RemoveOrderItemResponse
        {
            Order = orderProto
        };
    }

    public override async Task<UpdateOrderStatusResponse> UpdateOrderStatus(
        UpdateOrderStatusRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating order status: {OrderId} to {Status}",
            request.OrderId, request.Status);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var status = Enum.Parse<Domain.OrderAggregate.Enums.OrderStatus>(request.Status.ToString());

        var command = new UpdateOrderStatusCommand(orderId, status);
        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order with id {request.OrderId} not found"));
        }

        var query = new GetOrderByIdQuery(orderId);
        var order = await _mediator.Send(query);

        var orderProto = _mapper.Map<Order>(order);

        return new UpdateOrderStatusResponse
        {
            Order = orderProto
        };
    }

    public override async Task<ConfirmOrderResponse> ConfirmOrder(
        ConfirmOrderRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Confirming order: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var command = new UpdateOrderStatusCommand(orderId, Domain.OrderAggregate.Enums.OrderStatus.Confirmed);
        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order with id {request.OrderId} not found"));
        }

        return new ConfirmOrderResponse
        {
            //Success = success
            Order = _mapper.Map<Order>(await _mediator.Send(new GetOrderByIdQuery(orderId)))
        };
    }

    public override async Task<CancelOrderResponse> CancelOrder(
        CancelOrderRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Cancelling order: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var command = new CancelOrderCommand(orderId, request.Reason);
        var success = await _mediator.Send(command);

        return new CancelOrderResponse
        {
            Order = _mapper.Map<Order>(await _mediator.Send(new GetOrderByIdQuery(orderId)))
        };
    }

    public override async Task<SetDeliveryDetailsResponse> SetDeliveryDetails(
        SetDeliveryDetailsRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Setting delivery details for order: {OrderId}", request.OrderId);

        // Esta funcionalidad requiere un comando específico que no existe aún
        throw new RpcException(new Status(StatusCode.Unimplemented, "Method not implemented"));
    }

    public override async Task<AssignDeliveryDriverResponse> AssignDeliveryDriver(
        AssignDeliveryDriverRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Assigning driver: {DriverId} to order: {OrderId}",
            request.DeliveryDriverId, request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var driverId = DeliveryDriverId.Create(Guid.Parse(request.DeliveryDriverId));

        var command = new AssignDeliveryDriverCommand(orderId, driverId);
        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Order or driver not found"));
        }

        return new AssignDeliveryDriverResponse
        {
            Order = _mapper.Map<Order>(await _mediator.Send(new GetOrderByIdQuery(orderId)))
        };
    }

    public override async Task<MarkAsDeliveredResponse> MarkAsDelivered(
        MarkAsDeliveredRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Marking order as delivered: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var command = new UpdateOrderStatusCommand(orderId, Domain.OrderAggregate.Enums.OrderStatus.Delivered);
        var success = await _mediator.Send(command);

        return new MarkAsDeliveredResponse
        {
            Order = _mapper.Map<Order>(await _mediator.Send(new GetOrderByIdQuery(orderId)))
        };
    }

    public override async Task<ListOrdersResponse> ListOrders(
        ListOrdersRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Listing orders - Page: {Page}, Size: {Size}",
            request.PageNumber, request.PageSize);

        // Esta funcionalidad requiere queries con filtros que pueden no existir aún
        throw new RpcException(new Status(StatusCode.Unimplemented, "Method not implemented"));
    }
}
