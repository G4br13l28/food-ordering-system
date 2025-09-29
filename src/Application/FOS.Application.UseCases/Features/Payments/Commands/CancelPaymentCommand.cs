using MediatR;
using FOS.Domain.PaymentAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Commands;

public record CancelPaymentCommand(
    PaymentId PaymentId
) : IRequest<bool>;