using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    public CreateVehicleCommandValidator()
    {
        RuleFor(x => x.Make)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.MakeRequired)
            .MaximumLength(50);

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.ModelRequired)
            .MaximumLength(50);

        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.SpotRequired) // Reusing key or fixing bug as seen in Contracts
            .MaximumLength(10);
    }
}
