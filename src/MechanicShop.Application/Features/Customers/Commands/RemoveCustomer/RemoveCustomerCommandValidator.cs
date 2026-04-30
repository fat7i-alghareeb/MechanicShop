using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Customers.Commands.RemoveCustomer;

public sealed class RemoveCustomerCommandValidator : AbstractValidator<RemoveCustomerCommand>
{
    public RemoveCustomerCommandValidator()
    {
        RuleFor(request => request.CustomerId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.CustomerIdRequired);
    }
}