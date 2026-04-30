using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed class CreateRepairTaskPartCommandValidator : AbstractValidator<CreateRepairTaskPartCommand>
{
    public CreateRepairTaskPartCommandValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.PartEnglishNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.PartArabicNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.Cost)
            .GreaterThan(0).WithMessage(LocalizationKeys.Validation.PartCostPositive);

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage(LocalizationKeys.Validation.PartQuantityPositive);
    }
}