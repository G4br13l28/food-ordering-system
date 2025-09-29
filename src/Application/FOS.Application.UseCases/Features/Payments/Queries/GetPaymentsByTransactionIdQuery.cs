using MediatR;
using FOS.Domain.PaymentAggregate;

namespace FOS.Application.UseCases.Features.Payments.Queries;

public record GetPaymentsByTransactionIdQuery(
    string TransactionId
) : IRequest<Payment?>;