using MediatR;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.PaymentAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Queries;

public record GetPaymentByIdQuery(
    PaymentId PaymentId
) : IRequest<Payment?>;