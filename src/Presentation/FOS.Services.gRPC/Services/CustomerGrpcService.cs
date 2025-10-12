using AutoMapper;
using FOS.Application.UseCases.Features.Customers.Commands;
using FOS.Application.UseCases.Features.Customers.Queries;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Services.gRPC.Protos;
using Grpc.Core;
using MediatR;

namespace FOS.Services.gRPC.Services;

public class CustomerGrpcService : CustomerService.CustomerServiceBase
{
    private readonly ILogger<CustomerGrpcService> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public CustomerGrpcService(ILogger<CustomerGrpcService> logger,
        IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    public override async Task<CreateCustomerResponse> CreateCustomer(
        CreateCustomerRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Creating customer: {Email}", request.Email);
        var address = _mapper.Map<Application.UseCases.Features.Customers.Commands.Address>(request.Address);
        // Reemplaza la construcción de Address en CreateCustomerCommand por la versión totalmente calificada
        var command = new CreateCustomerCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            address
        );

        var customerId = await _mediator.Send(command);

        var customerQuery = new GetCustomerByIdQuery(customerId);
        var customer = await _mediator.Send(customerQuery);

        if (customer == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Customer creation failed"));
        }

        var customerProto = _mapper.Map<Customer>(customer);

        return new CreateCustomerResponse
        {
            Customer = customerProto
        };
    }

    public override async Task<GetCustomerResponse> GetCustomer(
        GetCustomerRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting customer: {Id}", request.Id);

        var customerId = CustomerId.Create(Guid.Parse(request.Id));
        var query = new GetCustomerByIdQuery(customerId);
        var customer = await _mediator.Send(query);

        if (customer == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Customer with id {request.Id} not found"));
        }

        var customerProto = _mapper.Map<Customer>(customer);

        return new GetCustomerResponse
        {
            Customer = customerProto
        };
    }

    public override async Task<UpdateCustomerResponse> UpdateCustomer(
        UpdateCustomerRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating customer: {Id}", request.Id);

        var customerId = CustomerId.Create(Guid.Parse(request.Id));
        var command = new UpdateCustomerCommand(
            customerId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Customer with id {request.Id} not found"));
        }

        var query = new GetCustomerByIdQuery(customerId);
        var customer = await _mediator.Send(query);

        var customerProto = _mapper.Map<Customer>(customer);

        return new UpdateCustomerResponse
        {
            Customer = customerProto
        };
    }

    public override async Task<UpdateCustomerAddressResponse> UpdateCustomerAddress(
        UpdateCustomerAddressRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Updating customer address: {Id}", request.Id);
        var addressDto = _mapper.Map<Application.UseCases.Features.Customers.Commands.Address>(request.Address);
        var customerId = CustomerId.Create(Guid.Parse(request.Id));
        var command = new UpdateCustomerCommand(
            customerId,
           Address: addressDto
        );

        var success = await _mediator.Send(command);

        if (!success)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Customer with id {request.Id} not found"));
        }

        var query = new GetCustomerByIdQuery(customerId);
        var customer = await _mediator.Send(query);

        var customerProto = _mapper.Map<Customer>(customer);

        return new UpdateCustomerAddressResponse
        {
            Customer = customerProto
        };
    }

    public override async Task<DeleteCustomerResponse> DeleteCustomer(
        DeleteCustomerRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Deleting customer: {Id}", request.Id);

        var customerId = CustomerId.Create(Guid.Parse(request.Id));
        var command = new DeleteCustomerCommand(customerId);

        var success = await _mediator.Send(command);

        return new DeleteCustomerResponse
        {
            Success = success
        };
    }

    public override async Task<ListCustomersResponse> ListCustomers(
        ListCustomersRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Listing customers - Page: {Page}, Size: {Size}",
            request.PageNumber, request.PageSize);

        var customersDto = await _mediator.Send(new GetAllCustomersQuery());
        var response = new ListCustomersResponse();

        if (customersDto.Any())
        {
            response.Customers.AddRange(_mapper.Map<IEnumerable<Customer>>(customersDto));
        }

        return response;

    }
}
