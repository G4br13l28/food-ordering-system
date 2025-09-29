using MediatR;
using FOS.Domain.PaymentAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Commands;

public record FailPaymentCommand(
    PaymentId PaymentId,
    string FailureReason
) : IRequest<bool>;