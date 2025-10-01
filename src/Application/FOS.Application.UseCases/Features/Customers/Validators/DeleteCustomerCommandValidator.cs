using FluentValidation;
using FOS.Application.UseCases.Features.Customers.Commands;

namespace FOS.Application.UseCases.Features.Customers.Validators;

public class DeleteCustomerCommandValidator : AbstractValidator<DeleteCustomerCommand>
{
    public DeleteCustomerCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotNull().WithMessage("Customer ID is required");
    }
}
