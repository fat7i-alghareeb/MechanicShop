using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed class CreateRepairTaskCommandValidator : AbstractValidator<CreateRepairTaskCommand>
{
    public CreateRepairTaskCommandValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.EnglishTaskNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.ArabicTaskNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.LaborCost)
            .GreaterThan(0).WithMessage(LocalizationKeys.Validation.LaborCostPositive);

        RuleFor(x => x.EstimatedDurationInMins)
            .NotNull().WithMessage(LocalizationKeys.Validation.DurationRequired);

        RuleFor(x => x.Parts)
            .NotNull().WithMessage(LocalizationKeys.Validation.PartListRequired)
            .Must(p => p.Count > 0).WithMessage(LocalizationKeys.Validation.AtLeastOnePart);

        RuleForEach(x => x.Parts).SetValidator(new CreateRepairTaskPartCommandValidator());
    }
}