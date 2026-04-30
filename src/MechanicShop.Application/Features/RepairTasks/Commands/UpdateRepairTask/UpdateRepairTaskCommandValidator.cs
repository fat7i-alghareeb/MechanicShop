using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask;

public sealed class UpdateRepairTaskCommandValidator : AbstractValidator<UpdateRepairTaskCommand>
{
    public UpdateRepairTaskCommandValidator()
    {
        RuleFor(x => x.RepairTaskId)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.RepairTaskIdRequired);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.EnglishTaskNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(LocalizationKeys.Validation.ArabicTaskNameRequired)
            .MaximumLength(100);

        RuleFor(x => x.LaborCost)
            .InclusiveBetween(1, 10000)
            .WithMessage(LocalizationKeys.Validation.LaborCostRange);

        RuleFor(x => x.EstimatedDurationInMins)
            .IsInEnum()
            .WithMessage(LocalizationKeys.Validation.DurationInvalid);

        RuleFor(x => x.Parts)
            .Must(p => p.Count > 0)
            .WithMessage(LocalizationKeys.Validation.AtLeastOnePart);

        RuleForEach(x => x.Parts).SetValidator(new UpdateRepairTaskPartCommandValidator());
    }
}