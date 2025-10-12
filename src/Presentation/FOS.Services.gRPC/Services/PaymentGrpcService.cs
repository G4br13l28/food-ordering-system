using AutoMapper;
using FOS.Application.UseCases.Features.Payments.Commands;
using FOS.Application.UseCases.Features.Payments.Queries;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.PaymentAggregate.Enums;
using FOS.Domain.PaymentAggregate.ValueObjects;
using FOS.Services.gRPC.Protos;
using Grpc.Core;
using MediatR;

namespace FOS.Services.gRPC.Services;

public class PaymentGrpcService : PaymentService.PaymentServiceBase
{
    private readonly ILogger<PaymentGrpcService> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public PaymentGrpcService(ILogger<PaymentGrpcService> logger,
        IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    public override async Task<CreatePaymentResponse> CreatePayment(
        CreatePaymentRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Creating payment for order: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var paymentMethod = Enum.Parse<Domain.PaymentAggregate.Enums.PaymentMethod>(request.PaymentMethod.ToString());

        var command = new CreatePaymentCommand(
            orderId,
            paymentMethod,
            (decimal)request.Amount
        );

        var paymentId = await _mediator.Send(command);

        var query = new GetPaymentByIdQuery(paymentId);
        var payment = await _mediator.Send(query);

        if (payment == null)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Payment creation failed"));
        }

        var paymentProto = _mapper.Map<Payment>(payment);

        return new CreatePaymentResponse
        {
            Payment = paymentProto
        };
    }

    public override async Task<GetPaymentResponse> GetPayment(
        GetPaymentRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting payment: {Id}", request.Id);

        var paymentId = PaymentId.Create(Guid.Parse(request.Id));
        var query = new GetPaymentByIdQuery(paymentId);
        var payment = await _mediator.Send(query);

        if (payment == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Payment with id {request.Id} not found"));
        }

        var paymentProto = _mapper.Map<Payment>(payment);

        return new GetPaymentResponse
        {
            Payment = paymentProto
        };
    }

    public override async Task<GetPaymentByOrderResponse> GetPaymentByOrder(
        GetPaymentByOrderRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Getting payment for order: {OrderId}", request.OrderId);

        var orderId = OrderId.Create(Guid.Parse(request.OrderId));
        var query = new GetPaymentsByOrderQuery(orderId);
        var payments = await _mediator.Send(query);

        var payment = payments.FirstOrDefault();

        if (payment == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Payment for order {request.OrderId} not found"));
        }

        var paymentProto = _mapper.Map<Payment>(payment);

        return new GetPaymentByOrderResponse
        {
            Payment = paymentProto
        };
    }

    public override async Task<MarkAsProcessingResponse> MarkAsProcessing(
        MarkAsProcessingRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Marking payment as processing: {PaymentId}", request.PaymentId);

        var paymentId = PaymentId.Create(Guid.Parse(request.PaymentId));
        var command = new ProcessPaymentCommand(paymentId, request.TransactionId, request.PaymentGateway);

        var success = await _mediator.Send(command);

        return new MarkAsProcessingResponse
        {
            Payment = success ? _mapper.Map<Payment>(await _mediator.Send(new GetPaymentByIdQuery(paymentId))) : null,
        };
    }

    public override async Task<MarkAsCompletedResponse> MarkAsCompleted(
        MarkAsCompletedRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Marking payment as completed: {PaymentId}", request.PaymentId);

        var paymentId = PaymentId.Create(Guid.Parse(request.PaymentId));
        
        var command = new CompletePaymentCommand(paymentId, request.TransactionId);

        var success = await _mediator.Send(command);

        return new MarkAsCompletedResponse
        {
            Payment = success ? _mapper.Map<Payment>(await _mediator.Send(new GetPaymentByIdQuery(paymentId))) : null,
        };
    }

    public override async Task<MarkAsFailedResponse> MarkAsFailed(
        MarkAsFailedRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Marking payment as failed: {PaymentId}", request.PaymentId);

        var paymentId = PaymentId.Create(Guid.Parse(request.PaymentId));
        var command = new FailPaymentCommand(paymentId, request.FailureReason);

        var success = await _mediator.Send(command);

        return new MarkAsFailedResponse
        {
            Payment = success ? _mapper.Map<Payment>(await _mediator.Send(new GetPaymentByIdQuery(paymentId))) : null
        };
    }

    public override async Task<MarkAsRefundedResponse> MarkAsRefunded(
        MarkAsRefundedRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Marking payment as refunded: {PaymentId}", request.PaymentId);

        var paymentId = PaymentId.Create(Guid.Parse(request.PaymentId));
        var command = new RefundPaymentCommand(paymentId);

        var success = await _mediator.Send(command);

        return new MarkAsRefundedResponse
        {
            Payment = success ? _mapper.Map<Payment>(await _mediator.Send(new GetPaymentByIdQuery(paymentId))) : null
        };
    }

    public override async Task<CancelPaymentResponse> CancelPayment(
        CancelPaymentRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Cancelling payment: {PaymentId}", request.PaymentId);

        var paymentId = PaymentId.Create(Guid.Parse(request.PaymentId));
        var command = new CancelPaymentCommand(paymentId);

        var success = await _mediator.Send(command);

        return new CancelPaymentResponse
        {
            Payment = success ? _mapper.Map<Payment>(await _mediator.Send(new GetPaymentByIdQuery(paymentId))) : null
        };
    }

    public override async Task<ListPaymentsResponse> ListPayments(
        ListPaymentsRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("Listing payments - Page: {Page}, Size: {Size}",
            request.PageNumber, request.PageSize);

        // Esta funcionalidad requiere queries con filtros que pueden no existir aún
        throw new RpcException(new Status(StatusCode.Unimplemented, "Method not implemented"));
    }
}
