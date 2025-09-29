using MediatR;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.PaymentAggregate.Enums;

namespace FOS.Application.UseCases.Features.Payments.Queries;

public record GetPaymentsByDateRangeQuery(
    DateTime StartDate,
    DateTime EndDate,
    PaymentStatus? Status = null,
    PaymentMethod? PaymentMethod = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<IEnumerable<Payment>>;