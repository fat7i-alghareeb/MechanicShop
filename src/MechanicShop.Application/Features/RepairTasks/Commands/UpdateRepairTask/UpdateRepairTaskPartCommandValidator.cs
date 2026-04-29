using FluentValidation;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask;

public class UpdateRepairTaskPartCommandValidator : AbstractValidator<UpdateRepairTaskPartCommand>
{
    public UpdateRepairTaskPartCommandValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("Part English name is required.")
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Part Arabic name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Cost)
            .InclusiveBetween(1, 10_000)
            .WithMessage("Cost must be between 1 and 10,000.");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(1, 10)
            .WithMessage("Quantity must be between 1 and 10.");
    }
}