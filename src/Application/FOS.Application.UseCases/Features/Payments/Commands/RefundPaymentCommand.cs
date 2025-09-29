using MediatR;
using FOS.Domain.PaymentAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Commands;

public record RefundPaymentCommand(
    PaymentId PaymentId
) : IRequest<bool>;