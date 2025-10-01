using FluentValidation;
using FOS.Application.UseCases.Features.Payments.Commands;

namespace FOS.Application.UseCases.Features.Payments.Validators;

public class CompletePaymentCommandValidator : AbstractValidator<CompletePaymentCommand>
{
    public CompletePaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotNull().WithMessage("Payment ID is required");

        RuleFor(x => x.TransactionId)
            .NotEmpty().WithMessage("Transaction ID is required")
            .MaximumLength(200).WithMessage("Transaction ID must not exceed 200 characters");
    }
}
