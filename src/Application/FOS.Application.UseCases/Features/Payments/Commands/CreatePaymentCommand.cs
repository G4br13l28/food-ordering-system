using MediatR;
using FOS.Domain.PaymentAggregate.ValueObjects;
using FOS.Domain.PaymentAggregate.Enums;
using FOS.Domain.OrderAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Commands;

public record CreatePaymentCommand(
    OrderId OrderId,
    PaymentMethod PaymentMethod,
    decimal Amount
) : IRequest<PaymentId>;