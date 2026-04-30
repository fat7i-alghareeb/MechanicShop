using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.EnglishNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.ArabicNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage(LocalizationKeys.Validation.EmailInvalid)
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
          .NotEmpty().WithMessage(LocalizationKeys.Validation.PhoneNumberRequired)
          .Matches(@"^\+?\d{7,15}$").WithMessage(LocalizationKeys.Validation.PhoneNumberFormat);

        RuleFor(x => x.Vehicles)
            .NotNull().WithMessage(LocalizationKeys.Validation.VehicleListRequired)
            .Must(p => p.Count > 0).WithMessage(LocalizationKeys.Validation.AtLeastOneVehicle);

        RuleForEach(x => x.Vehicles).SetValidator(new UpdateVehicleCommandValidator());
    }
}