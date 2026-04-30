using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
{
    public UpdateVehicleCommandValidator()
    {
        RuleFor(x => x.Make)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.MakeRequired)
            .MaximumLength(50);

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.ModelRequired)
            .MaximumLength(50);

        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.SpotRequired)
            .MaximumLength(10);
    }
}