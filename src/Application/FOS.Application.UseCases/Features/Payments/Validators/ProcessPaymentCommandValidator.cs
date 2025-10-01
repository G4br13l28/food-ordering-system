using FluentValidation;
using FOS.Application.UseCases.Features.Payments.Commands;

namespace FOS.Application.UseCases.Features.Payments.Validators;

public class ProcessPaymentCommandValidator : AbstractValidator<ProcessPaymentCommand>
{
    public ProcessPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotNull().WithMessage("Payment ID is required");

        When(x => !string.IsNullOrEmpty(x.TransactionId), () =>
        {
            RuleFor(x => x.TransactionId)
                .MaximumLength(200).WithMessage("Transaction ID must not exceed 200 characters");
        });

        When(x => !string.IsNullOrEmpty(x.PaymentGateway), () =>
        {
            RuleFor(x => x.PaymentGateway)
                .MaximumLength(100).WithMessage("Payment gateway must not exceed 100 characters");
        });
    }
}
