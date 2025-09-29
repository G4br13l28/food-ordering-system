using MediatR;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.OrderAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Payments.Queries;

public record GetPaymentsByOrderQuery(
    OrderId OrderId
) : IRequest<IEnumerable<Payment>>;