using AutoMapper;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;
using FOS.Application.UseCases.Features.DeliveryDrivers.Queries;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Services.gRPC.Protos;
using Grpc.Core;
using MediatR;

namespace FOS.Services.gRPC.Services;

public class DeliveryDriverGrpcService : DeliveryDriverService.DeliveryDriverServiceBase
{
    private readonly ILogger<DeliveryDriverGrpcService> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public DeliveryDriverGrpcService(ILogger<DeliveryDriverGrpcService> logger,
        IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    public override async Task<CreateDeliveryDriverResponse> CreateDeliveryDriver(
        CreateDeliveryDriverRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Creating delivery driver: {Email}", request.Email);

        var command = new CreateDeliveryDriverCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.LicenseNumber,
            request.VehicleType,
            request.VehiclePlate
        );

        var driverId = await _mediator.Send(command);

        var query = new GetDeliveryDriverByIdQuery(driverId);
        var driver = await _mediator.Send(query);

        if (driver == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Delivery driver creation failed"));
        }

        var driverProto = _mapper.Map<DeliveryDriver>(driver);

        return new CreateDeliveryDriverResponse
        {
            DeliveryDriver = driverProto
        };
    }

    public override async Task<GetDeliveryDriverResponse> GetDeliveryDriver(
        GetDeliveryDriverRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting delivery driver: {Id}", request.Id);

        var driverId = DeliveryDriverId.Create(Guid.Parse(request.Id));
        var query = new GetDeliveryDriverByIdQuery(driverId);
        var driver = await _mediator.Send(query);

        if (driver == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Delivery driver with id {request.Id} not found"));
        }

        var driverProto = _mapper.Map<DeliveryDriver>(driver);

        return new GetDeliveryDriverResponse
        {
            DeliveryDriver = driverProto
        };
    }

    public override async Task<UpdateDeliveryDriverResponse> UpdateDeliveryDriver(
        UpdateDeliveryDriverRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating delivery driver: {Id}", request.Id);

        var driverId = DeliveryDriverId.Create(Guid.Parse(request.Id));
        var command = new UpdateDeliveryDriverCommand(
            driverId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.LicenseNumber,
            request.VehicleType,
            request.VehiclePlate
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Delivery driver with id {request.Id} not found"));
        }

        var query = new GetDeliveryDriverByIdQuery(driverId);
        var driver = await _mediator.Send(query);

        var driverProto = _mapper.Map<DeliveryDriver>(driver);

        return new UpdateDeliveryDriverResponse
        {
            DeliveryDriver = driverProto
        };
    }

    public override async Task<UpdateDriverStatusResponse> UpdateDriverStatus(
        UpdateDriverStatusRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating driver status: {Id} to {Status}",
            request.Id, request.Status);

        var driverId = DeliveryDriverId.Create(Guid.Parse(request.Id));

        // Convert gRPC DriverStatus to Domain DriverStatus
        var domainStatus = request.Status switch
        {
            Protos.DriverStatus.Available => Domain.DeliveryDriverAggregate.Enums.DriverStatus.Available,
            Protos.DriverStatus.Busy => Domain.DeliveryDriverAggregate.Enums.DriverStatus.Busy,
            Protos.DriverStatus.Offline => Domain.DeliveryDriverAggregate.Enums.DriverStatus.Offline,
            Protos.DriverStatus.OnDelivery => Domain.DeliveryDriverAggregate.Enums.DriverStatus.OnDelivery,
            _ => Domain.DeliveryDriverAggregate.Enums.DriverStatus.Offline
        };

        var command = new UpdateDriverAvailabilityCommand(driverId, domainStatus);

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Delivery driver with id {request.Id} not found"));
        }

        var query = new GetDeliveryDriverByIdQuery(driverId);
        var driver = await _mediator.Send(query);
        var driverProto = _mapper.Map<DeliveryDriver>(driver);

        return new UpdateDriverStatusResponse
        {
            DeliveryDriver = driverProto
        };
    }

    public override async Task<DeleteDeliveryDriverResponse> DeleteDeliveryDriver(
        DeleteDeliveryDriverRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Deleting delivery driver: {Id}", request.Id);

        var driverId = DeliveryDriverId.Create(Guid.Parse(request.Id));
        var command = new DeleteDeliveryDriverCommand(driverId);

        var success = await _mediator.Send(command);

        return new DeleteDeliveryDriverResponse
        {
            Success = success
        };
    }

    public override async Task<ListDeliveryDriversResponse> ListDeliveryDrivers(
        ListDeliveryDriversRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Listing delivery drivers - Page: {Page}, Size: {Size}",
            request.PageNumber, request.PageSize);

        var query = new GetAllDeliveryDriversQuery();
        var drivers = await _mediator.Send(query);

        var response = new ListDeliveryDriversResponse();

        if (drivers.Any())
        {
            response.DeliveryDrivers.AddRange(_mapper.Map<IEnumerable<DeliveryDriver>>(drivers));
        }

        return response;
    }

    public override async Task<GetAvailableDriversResponse> GetAvailableDrivers(
        GetAvailableDriversRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting available drivers - Page: {Page}, Size: {Size}",
            request.PageNumber, request.PageSize);

        var query = new GetAvailableDeliveryDriversQuery();
        var drivers = await _mediator.Send(query);

        var response = new GetAvailableDriversResponse();

        if (drivers.Any())
        {
            response.DeliveryDrivers.AddRange(_mapper.Map<IEnumerable<DeliveryDriver>>(drivers));
        }

        return response;
    }
}
