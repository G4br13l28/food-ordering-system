using MediatR;
using FOS.Domain.PaymentAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Commands;

public record ProcessPaymentCommand(
    PaymentId PaymentId,
    string? TransactionId = null,
    string? PaymentGateway = null
) : IRequest<bool>;