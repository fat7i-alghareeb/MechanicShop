using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask;

public sealed class UpdateRepairTaskPartCommandValidator : AbstractValidator<UpdateRepairTaskPartCommand>
{
    public UpdateRepairTaskPartCommandValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.PartEnglishNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.PartArabicNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.Cost)
            .InclusiveBetween(1, 10000)
            .WithMessage(LocalizationKeys.Validation.PartCostRange);

        RuleFor(x => x.Quantity)
            .InclusiveBetween(1, 10)
            .WithMessage(LocalizationKeys.Validation.PartQuantityRange);
    }
}