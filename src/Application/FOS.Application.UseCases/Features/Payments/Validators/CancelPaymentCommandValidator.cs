using FluentValidation;
using FOS.Application.UseCases.Features.Payments.Commands;

namespace FOS.Application.UseCases.Features.Payments.Validators;

public class CancelPaymentCommandValidator : AbstractValidator<CancelPaymentCommand>
{
    public CancelPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotNull().WithMessage("Payment ID is required");
    }
}
