using FluentValidation;
using FOS.Application.UseCases.Features.Payments.Commands;

namespace FOS.Application.UseCases.Features.Payments.Validators;

public class FailPaymentCommandValidator : AbstractValidator<FailPaymentCommand>
{
    public FailPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotNull().WithMessage("Payment ID is required");

        RuleFor(x => x.FailureReason)
            .NotEmpty().WithMessage("Failure reason is required")
            .MaximumLength(500).WithMessage("Failure reason must not exceed 500 characters");
    }
}
