using FluentValidation;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed class CreateRepairTaskPartCommandValidator : AbstractValidator<CreateRepairTaskPartCommand>
{
    public CreateRepairTaskPartCommandValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("Part English name is required.")
            .MaximumLength(100);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Part Arabic name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Cost)
            .GreaterThan(0).WithMessage("Part cost must be greater than 0.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be at least 1.");
    }
}