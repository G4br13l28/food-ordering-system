using AutoMapper;
using FOS.Application.UseCases.Features.Menus.Commands;
using FOS.Application.UseCases.Features.Menus.Queries;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Services.gRPC.Protos;
using Grpc.Core;
using MediatR;

namespace FOS.Services.gRPC.Services;

public class MenuGrpcService : MenuService.MenuServiceBase
{
    private readonly ILogger<MenuGrpcService> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public MenuGrpcService(ILogger<MenuGrpcService> logger,
        IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    public override async Task<CreateMenuResponse> CreateMenu(
        CreateMenuRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Creating menu: {Name} for restaurant: {RestaurantId}",
            request.Name, request.RestaurantId);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.RestaurantId));
        var command = new CreateMenuCommand(
            restaurantId,
            request.Name,
            request.Description
        );

        var menuId = await _mediator.Send(command);

        var query = new GetMenuByIdQuery(menuId);
        var menu = await _mediator.Send(query);

        if (menu == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Menu creation failed"));
        }

        var menuProto = _mapper.Map<Menu>(menu);

        return new CreateMenuResponse
        {
            Menu = menuProto
        };
    }

    public override async Task<GetMenuResponse> GetMenu(
        GetMenuRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting menu: {Id}", request.Id);

        var menuId = MenuId.Create(Guid.Parse(request.Id));
        var query = new GetMenuByIdQuery(menuId);
        var menu = await _mediator.Send(query);

        if (menu == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Menu with id {request.Id} not found"));
        }

        var menuProto = _mapper.Map<Menu>(menu);

        return new GetMenuResponse
        {
            Menu = menuProto
        };
    }

    public override async Task<UpdateMenuResponse> UpdateMenu(
        UpdateMenuRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating menu: {Id}", request.Id);

        var menuId = MenuId.Create(Guid.Parse(request.Id));
        var command = new UpdateMenuCommand(
            menuId,
            request.Name,
            request.Description
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Menu with id {request.Id} not found"));
        }

        var query = new GetMenuByIdQuery(menuId);
        var menu = await _mediator.Send(query);

        var menuProto = _mapper.Map<Menu>(menu);

        return new UpdateMenuResponse
        {
            Menu = menuProto
        };
    }

    public override async Task<DeleteMenuResponse> DeleteMenu(
        DeleteMenuRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Deleting menu: {Id}", request.Id);

        var menuId = MenuId.Create(Guid.Parse(request.Id));
        var command = new DeleteMenuCommand(menuId);

        var success = await _mediator.Send(command);

        return new DeleteMenuResponse
        {
            Success = success
        };
    }

    public override async Task<AddMenuItemResponse> AddMenuItem(
        AddMenuItemRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Adding menu item: {Name} to menu: {MenuId}",
            request.Name, request.MenuId);

        var menuId = MenuId.Create(Guid.Parse(request.MenuId));
        var command = new AddMenuItemCommand(
            menuId,
            request.Name,
            request.Description,
            (decimal)request.Price,
            request.Category,
            request.IsAvailable,
            request.ImageUrl
        );

        var menuItemId = await _mediator.Send(command);

        var query = new GetMenuItemByIdQuery(menuItemId);
        var menuItem = await _mediator.Send(query);

        if (menuItem == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Menu item creation failed"));
        }

        var menuItemProto = _mapper.Map<MenuItem>(menuItem);

        return new AddMenuItemResponse
        {
            MenuItem = menuItemProto
        };
    }

    public override async Task<UpdateMenuItemResponse> UpdateMenuItem(
        UpdateMenuItemRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating menu item: {MenuItemId} in menu: {MenuId}",
            request.MenuItemId, request.MenuId);

        var menuId = MenuId.Create(Guid.Parse(request.MenuId));
        var menuItemId = MenuItemId.Create(Guid.Parse(request.MenuItemId));

        var command = new UpdateMenuItemCommand(
            //menuId,
            menuItemId,
            request.Name,
            request.Description,
            (decimal)request.Price,
            request.Category,
            request.IsAvailable,
            request.ImageUrl
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Menu item with id {request.MenuItemId} not found"));
        }

        var query = new GetMenuItemByIdQuery(menuItemId);
        var menuItem = await _mediator.Send(query);

        var menuItemProto = _mapper.Map<MenuItem>(menuItem);

        return new UpdateMenuItemResponse
        {
            MenuItem = menuItemProto
        };
    }

    public override async Task<RemoveMenuItemResponse> RemoveMenuItem(
        RemoveMenuItemRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Removing menu item: {MenuItemId} from menu: {MenuId}",
            request.MenuItemId, request.MenuId);

        var menuId = MenuId.Create(Guid.Parse(request.MenuId));
        var menuItemId = MenuItemId.Create(Guid.Parse(request.MenuItemId));

        var command = new RemoveMenuItemCommand(menuId, menuItemId);
        var success = await _mediator.Send(command);

        return new RemoveMenuItemResponse
        {
            Success = success
        };
    }

    public override async Task<GetMenuItemResponse> GetMenuItem(
        GetMenuItemRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting menu item: {MenuItemId}", request.MenuItemId);

        var menuItemId = MenuItemId.Create(Guid.Parse(request.MenuItemId));
        var query = new GetMenuItemByIdQuery(menuItemId);
        var menuItem = await _mediator.Send(query);

        if (menuItem == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Menu item with id {request.MenuItemId} not found"));
        }

        var menuItemProto = _mapper.Map<MenuItem>(menuItem);

        return new GetMenuItemResponse
        {
            MenuItem = menuItemProto
        };
    }

    public override async Task<ListMenusByRestaurantResponse> ListMenusByRestaurant(
        ListMenusByRestaurantRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Listing menus for restaurant: {RestaurantId} - Page: {Page}, Size: {Size}",
            request.RestaurantId, request.PageNumber, request.PageSize);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.RestaurantId));
        var query = new GetMenusByRestaurantQuery(restaurantId);

        var menus = await _mediator.Send(query);
        var response = new ListMenusByRestaurantResponse();

        if (menus.Any())
        {
            response.Menus.AddRange(_mapper.Map<IEnumerable<Menu>>(menus));
        }

        return response;
    }
}
