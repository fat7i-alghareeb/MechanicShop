using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.WorkOrders.Commands.UpdateWorkOrderRepairTasks;

public sealed class UpdateWorkOrderRepairTasksCommandValidator : AbstractValidator<UpdateWorkOrderRepairTasksCommand>
{
    public UpdateWorkOrderRepairTasksCommandValidator()
    {
        RuleFor(request => request.WorkOrderId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.WorkOrderIdRequired);

        RuleFor(request => request.RepairTaskIds)
            .Must(repairTaskIds => repairTaskIds.Length > 0)
            .WithMessage(LocalizationKeys.Validation.AtLeastOneRepairTaskProvided);
    }
}