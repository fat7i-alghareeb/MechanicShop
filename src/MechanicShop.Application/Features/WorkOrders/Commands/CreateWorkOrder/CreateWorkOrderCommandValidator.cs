using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.WorkOrders.Commands.CreateWorkOrder;

public sealed class CreateWorkOrderCommandValidator : AbstractValidator<CreateWorkOrderCommand>
{
    public CreateWorkOrderCommandValidator()
    {
        RuleFor(request => request.VehicleId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.VehicleRequired);

        RuleFor(request => request.StartAt)
            .Must(startAtUtc => startAtUtc > DateTimeOffset.UtcNow)
            .WithMessage(LocalizationKeys.Validation.StartAtFuture);

        RuleFor(request => request.RepairTaskIds)
            .Must(repairTaskIds => repairTaskIds.Count > 0)
            .WithMessage(LocalizationKeys.Validation.AtLeastOneRepairTask);

        RuleFor(request => request.LaborId)
            .Must(laborId => laborId != Guid.Empty)
            .WithMessage(LocalizationKeys.Validation.LaborIdOptionalNotEmpty);

        RuleFor(request => request.Spot)
           .IsInEnum()
           .WithMessage(LocalizationKeys.Validation.SpotInvalid);
    }
}