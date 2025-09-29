using MediatR;
using FOS.Domain.PaymentAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Commands;

public record CompletePaymentCommand(
    PaymentId PaymentId,
    string TransactionId
) : IRequest<bool>;