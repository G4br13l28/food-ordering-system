using MediatR;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.PaymentAggregate.ValueObjects;
using FOS.Application.UseCases.Features.Payments.Commands;
using FOS.Application.Interface.Persistence;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Commands;

public class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, PaymentId>
{
    private readonly IFoodOrderingDbContext _context;

    public CreatePaymentHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<PaymentId> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = Payment.Create(
            request.OrderId,
            request.PaymentMethod,
            request.Amount);

        await _context.Payments.AddAsync(payment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return payment.Id;
    }
}