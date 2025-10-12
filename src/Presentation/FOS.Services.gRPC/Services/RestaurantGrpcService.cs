using AutoMapper;
using FOS.Application.UseCases.Features.Restaurants.Commands;
using FOS.Application.UseCases.Features.Restaurants.Queries;
using FOS.Domain.RestaurantAggregate.Enums;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Services.gRPC.Protos;
using Grpc.Core;
using MediatR;

namespace FOS.Services.gRPC.Services;

public class RestaurantGrpcService : RestaurantService.RestaurantServiceBase
{
    private readonly ILogger<RestaurantGrpcService> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public RestaurantGrpcService(ILogger<RestaurantGrpcService> logger,
        IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    public override async Task<CreateRestaurantResponse> CreateRestaurant(
        CreateRestaurantRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Creating restaurant: {Name}", request.Name);

        var address = _mapper.Map<FOS.Application.UseCases.Features.Restaurants.Commands.RestaurantAddress>(request.Address);

        var command = new CreateRestaurantCommand(
            request.Name,
            request.Description,
            request.Email,
            request.PhoneNumber,
            address,
            request.CuisineType,
            request.OpeningTime.ToTimeSpan(), // FIX: Convert Duration to TimeSpan
            request.ClosingTime.ToTimeSpan()  // FIX: Convert Duration to TimeSpan
        );

        var restaurantId = await _mediator.Send(command);

        var query = new GetRestaurantByIdQuery(restaurantId);
        var restaurant = await _mediator.Send(query);

        if (restaurant == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Restaurant creation failed"));
        }

        var restaurantProto = _mapper.Map<Restaurant>(restaurant);

        return new CreateRestaurantResponse
        {
            Restaurant = restaurantProto
        };
    }

    public override async Task<GetRestaurantResponse> GetRestaurant(
        GetRestaurantRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting restaurant: {Id}", request.Id);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.Id));
        var query = new GetRestaurantByIdQuery(restaurantId);
        var restaurant = await _mediator.Send(query);

        if (restaurant == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Restaurant with id {request.Id} not found"));
        }

        var restaurantProto = _mapper.Map<Restaurant>(restaurant);

        return new GetRestaurantResponse
        {
            Restaurant = restaurantProto
        };
    }

    public override async Task<UpdateRestaurantResponse> UpdateRestaurant(
        UpdateRestaurantRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating restaurant: {Id}", request.Id);

        //var address = _mapper.Map<FOS.Application.UseCases.Features.Restaurants.Commands.RestaurantAddress>(request.Address);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.Id));
        var command = new UpdateRestaurantCommand(
            restaurantId,
            request.Name,
            request.Description,
            request.Email,
            request.PhoneNumber,
            //request.Address != null ? new FOS.Application.UseCases.Features.Restaurants.Commands.RestaurantAddress(
            //    request.Address.Street,
            //    request.Address.City,
            //    request.Address.State,
            //    request.Address.ZipCode,
            //    request.Address.Country
            //) : null,
            null,
            request.CuisineType,
            !string.IsNullOrEmpty(request.OpeningTime.ToTimeSpan().ToString()) ? request.OpeningTime.ToTimeSpan() : null,
            !string.IsNullOrEmpty(request.ClosingTime.ToTimeSpan().ToString()) ? request.ClosingTime.ToTimeSpan() : null
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Restaurant with id {request.Id} not found"));
        }

        var query = new GetRestaurantByIdQuery(restaurantId);
        var restaurant = await _mediator.Send(query);

        var restaurantProto = _mapper.Map<Restaurant>(restaurant);

        return new UpdateRestaurantResponse
        {
            Restaurant = restaurantProto
        };
    }

    public override async Task<UpdateRestaurantAddressResponse> UpdateRestaurantAddress(
        UpdateRestaurantAddressRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating restaurant address: {Id}", request.Id);
        
        var address = _mapper.Map<FOS.Application.UseCases.Features.Restaurants.Commands.RestaurantAddress>(request.Address);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.Id));
        var command = new UpdateRestaurantCommand(
            restaurantId,
            Address: address
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Restaurant with id {request.Id} not found"));
        }

        var query = new GetRestaurantByIdQuery(restaurantId);
        var restaurant = await _mediator.Send(query);

        var restaurantProto = _mapper.Map<Restaurant>(restaurant);

        return new UpdateRestaurantAddressResponse
        {
            Restaurant = restaurantProto
        };
    }

    public override async Task<ChangeRestaurantStatusResponse> ChangeRestaurantStatus(
        ChangeRestaurantStatusRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Changing restaurant status: {Id} to {Status}",
            request.Id, request.Status);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.Id));
        var status = Enum.Parse<Domain.RestaurantAggregate.Enums.RestaurantStatus>(request.Status.ToString());

        var command = new UpdateRestaurantStatusCommand(restaurantId, status);
        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Restaurant with id {request.Id} not found"));
        }

        var restaurant = await _mediator.Send(new GetRestaurantByIdQuery(restaurantId));

        return new ChangeRestaurantStatusResponse
        {
            Restaurant = restaurant is not null ? _mapper.Map<Restaurant>(restaurant) : null
        };
    }

    public override async Task<DeleteRestaurantResponse> DeleteRestaurant(
        DeleteRestaurantRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Deleting restaurant: {Id}", request.Id);

        var restaurantId = RestaurantId.Create(Guid.Parse(request.Id));
        var command = new DeleteRestaurantCommand(restaurantId);

        var success = await _mediator.Send(command);

        return new DeleteRestaurantResponse
        {
            Success = success
        };
    }

    public override async Task<ListRestaurantsResponse> ListRestaurants(
        ListRestaurantsRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Listing restaurants - Page: {Page}, Size: {Size}",
            request.PageNumber, request.PageSize);

        var query = new GetAllRestaurantsQuery(
            request.PageNumber,
            request.PageSize
        );

        var restaurants = await _mediator.Send(query);
        var response = new ListRestaurantsResponse();

        if (restaurants.Any())
        {
            response.Restaurants.AddRange(_mapper.Map<IEnumerable<Restaurant>>(restaurants));
        }

        return response;
    }
}
